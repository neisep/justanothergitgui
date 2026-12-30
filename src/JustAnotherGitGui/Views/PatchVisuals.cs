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

    internal static Control RenderRow(PatchRow row, bool split, bool wrap)
    {
        if (row.Header)
        {
            var title = Text(row.Left);
            title.Foreground = TitleColor;
            if (wrap) title.TextWrapping = TextWrapping.Wrap;
            return new Border { Background = TitleBackground, Padding = new Thickness(16, 5), Child = title };
        }
        if (!split) return Line(row, false, false, wrap);
        var pair = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
        var right = Line(row, true, true, wrap);
        Grid.SetColumn(right, 1);
        pair.Children.Add(Line(row, true, false, wrap));
        pair.Children.Add(right);
        pair.Children.Add(new Border { Background = Divider, Width = 1, HorizontalAlignment = HorizontalAlignment.Right });
        return pair;
    }

    internal static Control Line(PatchRow row, bool split, bool right, bool wrap = false)
    {
        var text = right ? row.Right : row.Left;
        // An unpaired line only needs the space for its opposite gutter.
        if (split && text.Length == 0) return new Border { MinWidth = 34, MinHeight = 22.2 };
        var added = text.StartsWith('+');
        var removed = text.StartsWith('-');
        var line = new DockPanel
        {
            MinHeight = 22.2,
            Background = added ? Added : removed ? Removed : null
        };
        void Number(string value)
        {
            var number = Text(value);
            number.Foreground = Muted;
            number.Width = value.Length > 3 ? 55 : 34;
            number.Padding = new Thickness(0, 0, 10, 0);
            number.TextAlignment = TextAlignment.Right;
            line.Children.Add(number);
        }
        if (!right) Number(row.Old);
        if (!split || right) Number(row.New);
        if (text.Length == 0) return line;

        var marker = Text(text[..1]);
        marker.Width = 20;
        marker.TextAlignment = TextAlignment.Center;
        marker.Foreground = added ? Green : Red;
        line.Children.Add(marker);

        var code = Text("");
        if (wrap) code.TextWrapping = TextWrapping.Wrap;
        Highlight(code, text[1..]);
        line.Children.Add(code);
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
