using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using JustAnotherGitGui.Models;

namespace JustAnotherGitGui.Views;

internal static class PatchVisuals
{
    private static readonly FontFamily Mono = new("Cascadia Mono,Consolas,DejaVu Sans Mono,monospace");
    private static readonly IBrush Added = Brush.Parse("#12392F");
    private static readonly IBrush Removed = Brush.Parse("#44232E");
    private static readonly IBrush Green = Brush.Parse("#61D6A0");
    private static readonly IBrush Red = Brush.Parse("#FF8C90");
    private static readonly IBrush Muted = Brush.Parse("#8796AC");
    private static readonly IBrush Keyword = Brush.Parse("#C79BFA");
    private static readonly IBrush Literal = Brush.Parse("#E9BB80");
    private static readonly IBrush TitleColor = Brush.Parse("#79B2FF");
    private static readonly IBrush TitleBackground = Brush.Parse("#233C5C");
    private static readonly IBrush Divider = Brush.Parse("#303744");
    private static readonly Regex Tokens = new(@"""[^""]*""|\b(public|class|private|var|return|sealed|readonly|async|await|string|bool|record|namespace|int|static|void|new|if|else|for|foreach|while|using|const|let|function|def|from|import|true|false|null|throw|try|catch|interface|enum|struct|fn|use|mod|pub|impl|match)\b");

    private static TextBlock Text(string text) => new()
    {
        Text = text, FontFamily = Mono, FontSize = 12, VerticalAlignment = VerticalAlignment.Center
    };

    internal static Control RenderRow(PatchRow row, bool split, bool wrap, bool canSplit = true)
    {
        if (row.Header)
        {
            var title = Text(row.Left);
            title.Foreground = TitleColor;
            if (wrap) title.TextWrapping = TextWrapping.Wrap;
            return new Border { Background = TitleBackground, Padding = new Thickness(16, 5), Child = title };
        }
        // The file status decides whether a comparison is possible. An ordinary
        // modification can also contain a hunk with only '+' or only '-' lines.
        if (!canSplit && row.Added != row.Deleted)
        {
            var text = row.Left.Length == 0 ? row.Right : row.Left;
            return Line(text, row.Added ? row.New : row.Old, wrap);
        }
        return split ? new SplitRow(row, wrap) : Line(row.Left, row.Old, wrap, secondNumber: row.New);
    }

    // The list measures unwrapped lines with infinite width. Split the visible
    // viewport instead, so the two sides scroll together around a fixed divider.
    private sealed class SplitRow : Panel
    {
        private readonly Control left;
        private readonly Control right;
        private readonly Border divider = new() { Background = Divider };
        private Rect viewport;

        public SplitRow(PatchRow row, bool wrap)
        {
            left = Line(row.Left, row.Old, wrap);
            right = Line(row.Right, row.New, wrap);
            Children.Add(left);
            Children.Add(right);
            Children.Add(divider);
            if (!wrap) EffectiveViewportChanged += ViewportChanged;
        }

        private void ViewportChanged(object? sender, EffectiveViewportChangedEventArgs e)
        {
            var next = e.EffectiveViewport;
            if (next.Width != viewport.Width) InvalidateMeasure();
            else if (next.X != viewport.X) InvalidateArrange();
            viewport = next;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            var column = new Size(availableSize.Width / 2, availableSize.Height);
            left.Measure(column);
            right.Measure(column);
            divider.Measure(column);
            // Only the overflow of the wider side needs horizontal scroll space.
            var width = double.IsInfinity(availableSize.Width)
                ? viewport.Width / 2 + Math.Max(left.DesiredSize.Width, right.DesiredSize.Width)
                : availableSize.Width;
            return new Size(width, Math.Max(left.DesiredSize.Height, right.DesiredSize.Height));
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            var half = (viewport.Width > 0 ? Math.Min(viewport.Width, finalSize.Width) : finalSize.Width) / 2;
            var width = finalSize.Width - half;
            // Replace the clip on scroll so the compositor sees the new rectangle.
            left.Clip = right.Clip = width > half
                ? new RectangleGeometry(new Rect(viewport.X, 0, half, finalSize.Height))
                : null;
            left.Arrange(new Rect(0, 0, width, finalSize.Height));
            right.Arrange(new Rect(half, 0, width, finalSize.Height));
            divider.Arrange(new Rect(viewport.X + half - 1, 0, 1, finalSize.Height));
            return finalSize;
        }
    }

    internal static Control Line(string text, string lineNumber, bool wrap = false, string? secondNumber = null)
    {
        // An unpaired line only needs the space for its opposite gutter.
        if (text.Length == 0) return new Border { MinWidth = 34, MinHeight = 22.2 };
        var added = text.StartsWith('+');
        var removed = text.StartsWith('-');
        var line = new DockPanel
        {
            MinHeight = 22.2,
            Background = added ? Added : removed ? Removed : null
        };
        TextBlock Cell(string value)
        {
            var cell = Text(value);
            if (wrap)
            {
                cell.VerticalAlignment = VerticalAlignment.Top;
                cell.Margin = new Thickness(0, 4);
            }
            line.Children.Add(cell);
            return cell;
        }
        void Number(string value)
        {
            var number = Cell(value);
            number.Foreground = Muted;
            number.Width = value.Length > 3 ? 55 : 34;
            number.Padding = new Thickness(0, 0, 10, 0);
            number.TextAlignment = TextAlignment.Right;
        }
        Number(lineNumber);
        if (secondNumber != null) Number(secondNumber);

        var marker = Cell(text[..1]);
        marker.Width = 20;
        marker.TextAlignment = TextAlignment.Center;
        marker.Foreground = added ? Green : Red;

        var code = Cell("");
        if (wrap) code.TextWrapping = TextWrapping.Wrap;
        Highlight(code, text[1..]);
        return line;
    }

    internal static void Highlight(TextBlock code, string text)
    {
        if (text.Length > 4096)
        {
            code.Text = text;
            return;
        }
        var start = 0;
        foreach (var token in Tokens.EnumerateMatches(text))
        {
            if (start < token.Index) code.Inlines!.Add(new Run(text[start..token.Index]));
            start = token.Index + token.Length;
            code.Inlines!.Add(new Run(text[token.Index..start]) { Foreground = text[token.Index] == '"' ? Literal : Keyword });
        }
        if (start == 0) code.Text = text;
        else if (start < text.Length) code.Inlines!.Add(new Run(text[start..]));
    }
}
