using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class MergeEditor : UserControl
{
    private readonly Conflict conflict = null!;
    private readonly List<SourceSide> sources = [];
    private bool refreshing, syncing, choosing, initialized;
    private int active;
    private (int Index, ConflictSide Pick, bool Omit)? pending;
    private readonly MergeDraft draft = null!;
    public string Result => draft.Result;
    internal int FilesSaved { get; set; }
    internal string? NextPath { get; private set; }
    internal string PrepareSave() => draft.PrepareSave();

    internal void SetFileProgress(int remaining, string? nextPath)
    {
        NextPath = nextPath;
        FilePosition.IsVisible = FilesSaved + remaining > 1;
        FilePosition.Text = $"File {FilesSaved + 1} of {FilesSaved + remaining}";
        SaveButton.Content = nextPath == null ? "Save and stage" : "Save & Next";
        ToolTip.SetTip(SaveButton, nextPath == null
            ? "Save this file and stage it for commit"
            : $"Save and stage this file, then open {nextPath}");
    }

    public event EventHandler? Cancelled;
    public event EventHandler? SaveRequested;

    public MergeEditor() => InitializeComponent();

    public MergeEditor(string path, Conflict conflict) : this()
    {
        this.conflict = conflict;
        draft = new MergeDraft(conflict);
        SetFileProgress(1, null);
        ToolTip.SetTip(PathLabel, path);
        PathLabel.Text = path;
        IncomingRef.Text = conflict.IncomingLabel;
        CurrentRef.Text = conflict.CurrentLabel;
        sources.Add(new SourceSide(this, ConflictSide.Incoming, IncomingText, IncomingMarks, IncomingNumbers, IncomingState));
        sources.Add(new SourceSide(this, ConflictSide.Current, CurrentText, CurrentMarks, CurrentNumbers, CurrentState));
        foreach (var side in sources)
        {
            side.Build();
            side.View.ScrollOffsetChanged += (_, _) => SyncSources(side);
        }

        Output.Document = draft.Document;
        Configure(Output);
        Output.TextArea.TextView.Margin = new Thickness(9, 0, 0, 0);
        if (Output.TextArea.LeftMargins.FirstOrDefault() is { } numbers) numbers.MinWidth = 41;
        var area = Output.TextArea;
        area.TextView.LineTransformers.Add(new Syntax());
        area.TextView.BackgroundRenderers.Add(new Shading(this, null));
        area.Caret.PositionChanged += (_, _) =>
        {
            if (choosing || !Output.IsKeyboardFocusWithin || !draft.Document.UndoStack.AcceptChanges) return;
            int at = Output.CaretOffset;
            for (int i = 0; i < draft.Spans.Count; i++)
            {
                var s = draft.Spans[i];
                if (at < s.Start || at >= Math.Max(s.Start + 1, s.End)) continue;
                if (active != i)
                {
                    active = i;
                    pending = null;
                    Refresh();
                    ScrollSources();
                }
                break;
            }
        };
        draft.Document.UpdateFinished += (_, _) =>
        {
            pending = null;
            Refresh();
        };
        draft.Document.UndoStack.PropertyChanged += (_, _) => UndoState();
        Refresh();
        Loaded += (_, _) => Dispatcher.UIThread.Post(() =>
        {
            if (!IsLoaded) return;
            if (!initialized)
            {
                Navigate(active);
                initialized = true;
            }
            foreach (var side in sources) side.Marks();
        }, DispatcherPriority.Loaded);
    }

    private static void Configure(TextEditor editor)
    {
        var opt = editor.Options;
        opt.EnableHyperlinks = false;
        opt.EnableEmailHyperlinks = false;
        opt.AllowScrollBelowDocument = false;
        opt.AcceptsTab = true;
        opt.ConvertTabsToSpaces = true;
        opt.IndentationSize = 4;
        opt.LineHeightFactor = 1.28;
        opt.HighlightCurrentLine = !editor.IsReadOnly;
        editor.TextArea.TextView.CurrentLineBackground = LineBackground;
        editor.TextArea.TextView.CurrentLineBorder = null;
        editor.TextArea.CaretBrush = Plain;
        editor.TextArea.SelectionBrush = Brush.Parse("#B4426699");
        editor.TextArea.SelectionForeground = Brushes.White;
        editor.TextArea.SelectionBorder = null;
    }

    // AvaloniaEdit 12.0.0 leaves its ScrollToVerticalOffset method unimplemented.
    private static void Scroll(TextEditor editor, double y, bool home = false)
    {
        var node = editor.TextArea.TextView.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault();
        if (node != null) node.Offset = new Vector(home ? 0 : node.Offset.X, Math.Max(0, y));
    }

    private void SyncSources(SourceSide source)
    {
        source.Marks();
        if (syncing || !IsLoaded) return;
        syncing = true;
        try
        {
            foreach (var other in sources)
                if (other != source && Math.Abs(other.View.VerticalOffset - source.View.VerticalOffset) > 0.25)
                    Scroll(other.Editor, source.View.VerticalOffset);
            MatchLargeBlock(source);
        }
        finally { syncing = false; }
    }

    private void MatchLargeBlock(SourceSide source)
    {
        if (!initialized || Output.IsKeyboardFocusWithin || !IsLoaded) return;
        var span = draft.Spans[active];
        if (span.Edited || span.Pick is not (ConflictSide.Incoming or ConflictSide.Current)) return;
        var group = source.Groups[active];
        var view = source.View;
        double height = group.Height * view.DefaultLineHeight;
        if (height < view.Bounds.Height) return;
        double above = view.VerticalOffset - view.GetVisualTopByDocumentLine(group.Start);
        if (above < -view.Bounds.Height || above > height) return;
        int line = draft.Document.GetLineByOffset(span.Start).LineNumber;
        var target = Output.TextArea.TextView;
        Scroll(Output, target.GetVisualTopByDocumentLine(line) + Math.Max(-3 * view.DefaultLineHeight, above));
    }

    private void RevealBlock()
    {
        var source = sources[0];
        var group = source.Groups[active];
        var view = source.View;
        double y = view.GetVisualTopByDocumentLine(group.Start) - view.VerticalOffset;
        double height = group.Height * view.DefaultLineHeight;
        if (y + height < 0 || y >= view.Bounds.Height || height < view.Bounds.Height && (y < 0 || y + height > view.Bounds.Height))
            ScrollSources();
    }

    private void ScrollSources()
    {
        foreach (var side in sources)
        {
            int line = side.Groups[active].Start;
            Scroll(side.Editor, side.View.GetVisualTopByDocumentLine(line) - side.View.DefaultLineHeight * 3, true);
        }
    }

    private void ScrollResult()
    {
        var s = draft.Spans[active];
        int line = draft.Document.GetLineByOffset(s.Start).LineNumber;
        var view = Output.TextArea.TextView;
        Output.Select(s.Start, 0);
        Output.CaretOffset = s.Start;
        Scroll(Output, view.GetVisualTopByDocumentLine(line) - view.DefaultLineHeight * 3, true);
    }

    private void Navigate(int index, bool scrollSources = true)
    {
        pending = null;
        active = index;
        Refresh();
        if (scrollSources) ScrollSources();
        else RevealBlock();
        ScrollResult();
        MatchLargeBlock(sources[0]);
    }

    private void Refresh()
    {
        refreshing = true;
        try
        {
            int remaining = draft.Spans.Count(s => !s.Resolved);
            Progress.Content = remaining > 0 ? $"{remaining} unresolved" : "All resolved";
            Progress.Foreground = remaining > 0 ? Warning : Current;
            Progress.IsEnabled = remaining > 0;
            Position.Text = $"Block {active + 1} / {draft.Spans.Count}";
            bool canSave = draft.CanSave;
            SaveButton.IsEnabled = pending == null && canSave;
            var span = draft.Spans[active];
            foreach (var side in sources)
            {
                for (int i = 0; i < side.Groups.Count; i++)
                {
                    var g = side.Groups[i];
                    var block = draft.Spans[i];
                    g.Check.IsChecked = (block.Pick & side.Side) != 0;
                    g.Check.IsEnabled = !block.Crossed;
                }
                var count = side.Groups[active].Length;
                side.State.Text = ((span.Pick & side.Side) != 0 ? "Selected  ·  " : "") +
                    (count == 0 ? "Deletion" : count == 1 ? "1 line" : $"{count} lines");
                side.State.Foreground = (span.Pick & side.Side) != 0 ? side.Ink : Muted;
                side.View.InvalidateLayer(KnownLayer.Background);
                side.Marks();
            }
            bool confirm = pending != null;
            Choices.IsVisible = !confirm;
            ConfirmControls.IsVisible = confirm;
            ClearButton.IsEnabled = (span.Resolved || span.Edited) && !span.Crossed;
            OmitButton.IsEnabled = (!span.Omitted || span.Edited) && !span.Crossed;
            string description = span switch
            {
                { Crossed: true } => "Manual edit spans blocks  ·  Undo to restore side selection",
                { Edited: true, Resolved: false } => "Choose a side or type here",
                { Edited: true } => "Edited manually",
                { Omitted: true } => "Neither side",
                { Pick: ConflictSide.Current } => "Current",
                { Pick: ConflictSide.Incoming } => "Incoming",
                { Pick: ConflictSide.Both } => span.IncomingFirst ? "Incoming then Current" : "Current then Incoming",
                _ => "Choose a side or type here"
            };
            ResultHint.Text = confirm ? $"Replace your edits in block {active + 1}?" :
                remaining == 0 && !canSave ? "Remove conflict markers to continue" :
                $"Block {active + 1}  ·  {description}" + (span.Resolved && !span.Edited ? "  ·  Editable" : "");
            ResultHint.Foreground = confirm || !span.Resolved || remaining == 0 && !canSave ? Warning : span.Edited ? Edited : Muted;
            Output.TextArea.TextView.InvalidateLayer(KnownLayer.Background);
            UndoState();
        }
        finally { refreshing = false; }
    }

    private void UndoState()
    {
        UndoButton.IsEnabled = draft.Document.UndoStack.CanUndo;
        RedoButton.IsEnabled = draft.Document.UndoStack.CanRedo;
    }

    private void Choose(int index, ConflictSide pick, bool omit = false, bool replace = false)
    {
        active = index;
        var span = draft.Spans[index];
        pending = null;
        if (span.Crossed)
        {
            Refresh();
            return;
        }
        RevealBlock();
        if (span.Edited && !replace)
        {
            pending = (index, pick, omit);
            Refresh();
            ScrollResult();
            return;
        }
        choosing = true;
        try
        {
            draft.Choose(index, pick, omit, replace);
            ScrollResult();
            MatchLargeBlock(sources[0]);
        }
        finally { choosing = false; }
        Refresh();
    }

    private void Omit(object? sender, RoutedEventArgs e) => Choose(active, 0, true);
    private void ClearSelection(object? sender, RoutedEventArgs e) => Choose(active, 0);
    private void KeepEdit(object? sender, RoutedEventArgs e) { pending = null; Refresh(); }
    private void ReplaceEdit(object? sender, RoutedEventArgs e)
    {
        if (pending is { } p) Choose(p.Index, p.Pick, p.Omit, true);
    }
    private void UndoEdit(object? sender, RoutedEventArgs e) { Output.Undo(); Refresh(); }
    private void RedoEdit(object? sender, RoutedEventArgs e) { Output.Redo(); Refresh(); }
    private void Cancel(object? sender, RoutedEventArgs e) => Cancelled?.Invoke(this, EventArgs.Empty);
    private void Save(object? sender, RoutedEventArgs e)
    {
        if (draft.CanSave && pending == null) SaveRequested?.Invoke(this, EventArgs.Empty);
    }
    private void PreviousConflict(object? sender, RoutedEventArgs e) => Navigate((active + draft.Spans.Count - 1) % draft.Spans.Count);
    private void NextConflict(object? sender, RoutedEventArgs e) => Navigate((active + 1) % draft.Spans.Count);
    private void NextUnresolved(object? sender, RoutedEventArgs e)
    {
        for (int i = 1; i <= draft.Spans.Count; i++)
        {
            int k = (active + i) % draft.Spans.Count;
            if (!draft.Spans[k].Resolved) { Navigate(k); return; }
        }
    }
}
