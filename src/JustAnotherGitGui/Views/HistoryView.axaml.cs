using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using JustAnotherGitGui.Models;
using JustAnotherGitGui.ViewModels;

namespace JustAnotherGitGui.Views;

public partial class HistoryView : UserControl
{
    public HistoryView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (model != null) model.PropertyChanged -= ModelChanged;
            model = DataContext as HistoryViewModel;
            if (model != null) model.PropertyChanged += ModelChanged;
            UpdateFiles();
        };
        FileRows.FileChosen += file =>
        {
            if (model != null) model.SelectedFile = file;
        };
        FilePreview.ItemTemplate = new FuncDataTemplate<PatchRow>((row, _) => row == null ? null :
            PatchVisuals.RenderRow(row, model?.Split == true, false, model?.SelectedFile?.CanSplit == true));
        CommitRows.SelectionChanged += (_, _) =>
        {
            if (CommitRows.SelectedItem is GraphRow row) CommitRows.ScrollIntoView(row);
        };
        FilePreview.PropertyChanged += (_, e) =>
        {
            if (e.Property == ItemsControl.ItemsSourceProperty && FilePreview.ItemCount > 0) FilePreview.ScrollIntoView(0);
        };
    }

    private HistoryViewModel? model;
    private void ModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(HistoryViewModel.Files) or nameof(HistoryViewModel.SelectedFile)
            or nameof(HistoryViewModel.TreeView)) UpdateFiles();
    }

    public void ResetFolders() => FileRows.ResetTree();
    private void UpdateFiles() => FileRows.Update(model?.Files ?? [], model?.TreeView == true, model?.SelectedFile);
    private void ExpandFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(true);
    private void CollapseFiles(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => FileRows.ExpandAll(false);
}

public sealed class CommitGraph : Control
{
    private static readonly IBrush[] Colors = new[] { "#79B2FF", "#61D6A0", "#BF95FA", "#F4C478", "#F48D97", "#67D5EB" }
        .Select(Brush.Parse).ToArray();
    private static readonly IBrush Panel = Brush.Parse("#151921");

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        InvalidateVisual();
    }

    public override void Render(DrawingContext context)
    {
        if (DataContext is not GraphRow row) return;
        var mid = Bounds.Height / 2;
        double X(int lane, int width) => width <= 3 ? 24 + 22 * lane : 12 + lane * (Bounds.Width - 24) / (width - 1);
        var width = Math.Max(row.TopWidth, row.Lane + 1);
        var center = new Point(X(row.Lane, width), mid);
        var color = Colors[row.Color % Colors.Length];
        if (row.Incoming) context.DrawLine(new Pen(color, 2), new Point(center.X, 0), center);
        foreach (var edge in row.Edges)
        {
            var start = edge.StartsAtNode ? center : new Point(X(edge.From, row.TopWidth), 0);
            var end = new Point(X(edge.To, row.BottomWidth), Bounds.Height);
            var pen = new Pen(Colors[edge.Color % Colors.Length], 2);
            if (start.X == end.X) context.DrawLine(pen, start, end);
            else
            {
                var curve = new StreamGeometry();
                using (var path = curve.Open())
                {
                    path.BeginFigure(start, false);
                    var y = (start.Y + end.Y) / 2;
                    path.CubicBezierTo(new(start.X, y), new(end.X, y), end);
                    path.EndFigure(false);
                }
                context.DrawGeometry(null, pen, curve);
            }
        }
        context.DrawEllipse(Panel, new Pen(color, 2), center, 5, 5);
        if (!row.IsMerge) context.DrawEllipse(color, null, center, 3, 3);
    }
}
