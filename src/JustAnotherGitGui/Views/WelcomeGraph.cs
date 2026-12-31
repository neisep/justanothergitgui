using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace JustAnotherGitGui.Views;

// Draw the welcome illustration as a single vector surface. The Viewbox scales it with the Git mark.
public sealed class WelcomeGraph : Control
{
    private static readonly IBrush Background = Brush.Parse("#151921");
    private static readonly Pen Dots = new(Brush.Parse("#394457"), 1.5, new DashStyle([1, 15], 0));
    private static readonly (Pen Line, Geometry Path, Point[] Commits)[] Tracks =
    [
        (new Pen(Brush.Parse("#79B2FF"), 2.5),
            Geometry.Parse("M0,41 H110 C157,41 146,97 200,97 M195,97 C247,97 234,41 288,41 H343 C395,41 383,97 438,97"),
            [new(94,41), new(294,41), new(343,41)]),
        (new Pen(Brush.Parse("#B698F4"), 2.5),
            Geometry.Parse("M0,153 H240 C292,153 281,97 332,97 M568,97 C620,97 609,41 661,41 H1000"),
            [new(149,153), new(224,153), new(668,41), new(733,41), new(883,41)]),
        (new Pen(Brush.Parse("#61D6A0"), 2.5),
            Geometry.Parse("M665,97 C717,97 706,153 758,153 H835 C887,153 876,97 928,97"),
            [new(765,153), new(833,153)]),
        (new Pen(Brush.Parse("#FF7957"), 2.5),
            Geometry.Parse("M0,97 H433 M568,97 H1000"),
            [new(121,97), new(197,97), new(333,97), new(433,97), new(568,97), new(665,97), new(792,97), new(928,97)])
    ];

    public override void Render(DrawingContext context)
    {
        for (var y = 13; y < 194; y += 28)
            context.DrawLine(Dots, new(8, y), new(992, y));
        foreach (var (line, path, _) in Tracks) context.DrawGeometry(null, line, path);
        foreach (var (line, _, commits) in Tracks)
        {
            foreach (var point in commits)
            {
                context.DrawEllipse(Background, line, point, 6, 6);
                context.DrawEllipse(line.Brush, null, point, 2.5, 2.5);
            }
        }
    }
}
