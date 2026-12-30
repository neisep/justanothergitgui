using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Views;

// The demo contains single-hunk examples. Both halves share the same vertical scroll.
internal static class DemoPatch
{
    private static readonly FontFamily Mono = new("Cascadia Mono,Consolas,DejaVu Sans Mono,monospace");
    public static Control Render(DemoFile file, bool preferSplit)
    {
        var split = preferSplit && file.CanSplit;
        var rows = PatchRow.Parse(file.Patch, split).ToArray();
        var header = Text(rows[0].Left);
        header.Foreground = Brush.Parse("#79B2FF");
        var columns = new Grid { ColumnDefinitions = new ColumnDefinitions(split ? "*,*" : "*") };
        var result = new StackPanel();
        result.Children.Add(new Border { Background = Brush.Parse("#233C5C"), Padding = new Thickness(16, 5), Height = 27, Child = header });
        result.Children.Add(columns);
        for (var side = 0; side < columns.ColumnDefinitions.Count; side++)
        {
            var pane = new StackPanel();
            foreach (var row in rows.Skip(1))
            {
                var line = !split ? PatchVisuals.RenderRow(row, split, false, file.CanSplit)
                    : side == 0 ? PatchVisuals.Line(row.Left, row.Old) : PatchVisuals.Line(row.Right, row.New);
                pane.Children.Add(line);
            }
            var scroll = new ScrollViewer
            {
                Content = pane, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            Grid.SetColumn(scroll, side);
            columns.Children.Add(scroll);
        }
        if (split) columns.Children.Add(new Border
        {
            Background = Brush.Parse("#303744"), Width = 1, HorizontalAlignment = HorizontalAlignment.Right
        });
        return result;
    }

    private static TextBlock Text(string text) => new()
    {
        Text = text, FontFamily = Mono, FontSize = 12, VerticalAlignment = VerticalAlignment.Center
    };

}
