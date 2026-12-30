using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using JustAnotherGitGui.Services;

namespace JustAnotherGitGui.Views;

public partial class MergeEditor
{
    private static readonly IBrush Current = Brush.Parse("#61D6A0");
    private static readonly IBrush Incoming = Brush.Parse("#79B2FF");
    private static readonly IBrush Muted = Brush.Parse("#91A0B7");
    private static readonly IBrush Warning = Brush.Parse("#E9BB80");
    private static readonly IBrush Plain = Brush.Parse("#E0E5EE");
    private static readonly IBrush Edited = Brush.Parse("#C8A6FF");
    private static readonly FontFamily Mono = new("Cascadia Mono,Consolas,DejaVu Sans Mono,monospace");
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    private static readonly IBrush BlueBackground = Brush.Parse("#19283D");
    private static readonly IBrush GreenBackground = Brush.Parse("#162D2A");
    private static readonly IBrush CombinedBackground = Brush.Parse("#28253B");
    private static readonly IBrush PendingBackground = Brush.Parse("#30291F");
    private static readonly IBrush BlueWord = Brush.Parse("#304D72");
    private static readonly IBrush GreenWord = Brush.Parse("#20503F");
    private static readonly IBrush LineBackground = Brush.Parse("#142DBAFF");
    private static readonly IBrush MutedBlue = Brush.Parse("#3D5A7D");
    private static readonly IBrush MutedGreen = Brush.Parse("#35604E");

    private sealed record Group(int Start, int Height, int Length, CheckBox Check);
    private sealed class SourceSide(MergeEditor owner, ConflictSide side, TextEditor editor, Canvas marks, Canvas numbers, TextBlock state)
    {
        public TextEditor Editor => editor;
        public TextBlock State => state;
        public TextView View => editor.TextArea.TextView;
        public ConflictSide Side => side;
        public IBrush Ink => side == ConflictSide.Current ? Current : Incoming;
        public IBrush Back => side == ConflictSide.Current ? GreenBackground : BlueBackground;
        public IBrush Dim => side == ConflictSide.Current ? MutedGreen : MutedBlue;
        public IBrush Word => side == ConflictSide.Current ? GreenWord : BlueWord;
        public readonly List<Group> Groups = [];
        public readonly Dictionary<int, string> Alternatives = [];
        public readonly List<int> Lines = [0];
        private readonly List<TextBlock> labels = [];

        public void Build()
        {
            var body = new StringBuilder();
            int number = 1;
            void Context(string value)
            {
                if (value.Length == 0) return;
                value = value.Replace("\r\n", "\n");
                body.Append(value);
                foreach (var c in value) if (c == '\n') Lines.Add(number++);
                if (!value.EndsWith('\n')) Lines.Add(number++);
            }
            var sections = owner.conflict.Sections;
            for (int i = 0; i < sections.Count; i++)
            {
                var section = sections[i];
                Context(section.Before);
                var own = section.Lines.Where(l => (l.Side & side) != 0).ToArray();
                var other = section.Lines.Where(l => l.Side != side).ToArray();
                int height = Math.Max(1, Math.Max(own.Length, other.Length));
                var check = BlockCheck(i);
                Groups.Add(new(Lines.Count, height, own.Length, check));
                marks.Children.Add(check);
                for (int j = 0; j < height; j++)
                {
                    if (j < own.Length)
                    {
                        if (own[j].Side != ConflictSide.Both)
                            Alternatives[Lines.Count] = j < other.Length ? other[j].Text.TrimEnd('\r', '\n') : "";
                        body.Append(own[j].Text.TrimEnd('\r', '\n'));
                        Lines.Add(number++);
                    }
                    else Lines.Add(0);
                    body.Append('\n');
                }
            }
            Context(owner.conflict.After);
            if (body.Length > 0 && body[^1] == '\n') body.Length--;
            editor.Document = new TextDocument(body.ToString());
            Configure(editor);
            View.LineTransformers.Add(new Syntax(this));
            View.BackgroundRenderers.Add(new Shading(owner, this));
            View.VisualLinesChanged += (_, _) => Marks();
            editor.SizeChanged += (_, _) => Marks();
            editor.AddHandler(PointerPressedEvent, (_, e) =>
            {
                int line = View.GetDocumentLineByVisualTop(e.GetPosition(View).Y + View.VerticalOffset).LineNumber;
                int index = Groups.FindIndex(g => line >= g.Start && line < g.Start + g.Height);
                if (index >= 0 && index != owner.active) owner.Navigate(index, false);
            }, RoutingStrategies.Tunnel);
            foreach (var area in new[] { numbers, marks })
                area.PointerWheelChanged += (_, e) =>
                {
                    Scroll(editor, View.VerticalOffset - View.DefaultLineHeight * 3 * e.Delta.Y);
                    e.Handled = true;
                };
        }

        public void Marks()
        {
            if (!View.VisualLinesValid || !owner.IsLoaded || View.Document == null) return;
            var margin = View.TranslatePoint(default, marks)?.Y ?? 7;
            var available = marks.Bounds.Height;
            int k = 0;
            foreach (var row in View.VisualLines)
            {
                int n = row.FirstDocumentLine.LineNumber;
                if (n >= Lines.Count || Lines[n] == 0) continue;
                if (labels.Count == k)
                {
                    var item = new TextBlock
                    {
                        FontFamily = Mono,
                        FontSize = 12,
                        Foreground = Muted,
                        TextAlignment = TextAlignment.Right,
                        Width = 39,
                        IsHitTestVisible = false
                    };
                    numbers.Children.Add(item);
                    labels.Add(item);
                }
                var label = labels[k++];
                label.IsVisible = true;
                label.Text = Lines[n].ToString(Culture);
                Canvas.SetTop(label, Math.Round(margin + row.VisualTop - View.VerticalOffset + (row.Height - 15) / 2));
            }
            for (int j = k; j < labels.Count; j++) labels[j].IsVisible = false;
            foreach (var group in Groups)
            {
                double y = View.GetVisualTopByDocumentLine(group.Start) - View.VerticalOffset + margin;
                double bottom = View.GetVisualTopByDocumentLine(group.Start + group.Height - 1) + View.DefaultLineHeight - View.VerticalOffset + margin;
                var box = group.Check;
                box.IsVisible = bottom > margin + 6 && y < available - 8;
                if (!box.IsVisible) continue;
                double top = Math.Min(Math.Max(margin, y), bottom - View.DefaultLineHeight);
                Canvas.SetTop(box, Math.Round(top + (View.DefaultLineHeight - box.Height) / 2));
            }
        }

        private CheckBox BlockCheck(int index)
        {
            var box = new CheckBox
            {
                Name = $"{side}{index + 1}", Classes = { "block" }, Foreground = Ink, Background = Dim
            };
            AutomationProperties.SetName(box, $"Include {side} block {index + 1}");
            ToolTip.SetTip(box, $"{side}  ·  Block {index + 1}  ·  Toggle entire block");
            box.IsCheckedChanged += (_, _) =>
            {
                if (!owner.refreshing)
                {
                    var pick = owner.draft.Spans[index].Pick;
                    owner.Choose(index, pick ^ side);
                }
            };
            return box;
        }
    }

    private sealed class Syntax(SourceSide? side = null) : DocumentColorizingTransformer
    {
        private static readonly Regex Keywords = new(@"""[^""]*""|//.*$|\b(?:[0-9]+|public|class|private|var|return|sealed|readonly|async|await|string|bool|record|namespace|int|static|void|new|if|else|for|foreach|in|while|using|const|true|false|null|throw|try|catch|interface|enum|struct)\b");
        private static readonly Regex Words = new(@"\w+|\s+|[^\w\s]+");
        private static readonly IBrush Keyword = Brush.Parse("#C79BFA");

        protected override void ColorizeLine(DocumentLine line)
        {
            if (line.Length == 0 || line.Length > 4096) return;
            var code = CurrentContext.Document.GetText(line);
            foreach (Match token in Keywords.Matches(code))
            {
                var ink = token.Value[0] switch { '"' or >= '0' and <= '9' => Warning, '/' => Muted, _ => Keyword };
                ChangeLinePart(line.Offset + token.Index, line.Offset + token.Index + token.Length,
                    element => element.TextRunProperties.SetForegroundBrush(ink));
            }
            if (side == null || !side.Alternatives.TryGetValue(line.LineNumber, out var other) || other.Length > 4096) return;
            var a = Words.Matches(code);
            var b = Words.Matches(other);
            if (a.Count != b.Count || a.Count == 0) return;
            if (Enumerable.Range(0, a.Count).Count(i => a[i].Value != b[i].Value) > Math.Max(2, a.Count / 3)) return;
            for (int i = 0; i < a.Count; i++)
            {
                var word = a[i];
                if (word.Value == b[i].Value || string.IsNullOrWhiteSpace(word.Value)) continue;
                ChangeLinePart(line.Offset + word.Index, line.Offset + word.Index + word.Length, element =>
                {
                    element.TextRunProperties.SetForegroundBrush(side.Ink);
                    element.TextRunProperties.SetBackgroundBrush(side.Word);
                });
            }
        }
    }

    private sealed class Shading(MergeEditor editor, SourceSide? source) : IBackgroundRenderer
    {
        public KnownLayer Layer => KnownLayer.Background;
        public void Draw(TextView view, DrawingContext context)
        {
            if (view.Document == null || !view.VisualLinesValid) return;
            for (int i = 0; i < editor.draft.Spans.Count; i++)
            {
                var block = editor.draft.Spans[i];
                bool focus = i == editor.active;
                int start, last;
                IBrush fill, border;
                string? hint = null;
                bool selected = true;
                if (source != null)
                {
                    var g = source.Groups[i];
                    start = g.Start;
                    last = start + g.Height - 1;
                    selected = (block.Pick & source.Side) != 0;
                    fill = source.Back;
                    border = selected ? source.Ink : source.Dim;
                    if (g.Length == 0) hint = "Deletion";
                }
                else
                {
                    start = view.Document.GetLineByOffset(block.Start).LineNumber;
                    last = view.Document.GetLineByOffset(Math.Max(block.Start, block.End - 1)).LineNumber;
                    (fill, border) = block switch
                    {
                        { Resolved: false } => (PendingBackground, Warning),
                        { Edited: true } => (CombinedBackground, Edited),
                        { Omitted: true } => (CombinedBackground, Edited),
                        { Pick: ConflictSide.Both } => (CombinedBackground, Edited),
                        { Pick: ConflictSide.Current } => (GreenBackground, Current),
                        { Pick: ConflictSide.Incoming } => (BlueBackground, Incoming),
                        _ => (PendingBackground, Warning)
                    };
                    if (!block.Resolved && view.Document.GetLineByNumber(start).Length == 0)
                        hint = $"Block {i + 1}  ·  Choose a side or type here";
                }
                double y = Math.Round(view.GetVisualTopByDocumentLine(start) - view.VerticalOffset);
                double bottom = Math.Round(view.GetVisualTopByDocumentLine(last) - view.VerticalOffset + view.DefaultLineHeight);
                double width = view.Bounds.Width;
                if (y > view.Bounds.Height || bottom < 0 || width <= 0) continue;
                if (source == null && block.Length == 0)
                {
                    context.FillRectangle(border, new Rect(0, y, width, 2));
                    continue;
                }
                context.FillRectangle(fill, new Rect(0, y, width, bottom - y));
                context.FillRectangle(border, new Rect(0, y, selected ? 3 : 2, bottom - y));
                if (focus)
                {
                    context.FillRectangle(border, new Rect(0, y, width, 1));
                    context.FillRectangle(border, new Rect(0, bottom - 1, width, 1));
                }
                if (hint != null)
                {
                    var text = new FormattedText(hint, Culture, FlowDirection.LeftToRight, new Typeface(Mono), 12, border);
                    context.DrawText(text, new Point(12, y + (view.DefaultLineHeight - text.Height) / 2));
                }
            }
        }
    }
}
