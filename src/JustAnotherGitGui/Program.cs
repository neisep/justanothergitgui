using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Fonts;
using Avalonia.Rendering.Composition;
using JustAnotherGitGui.Services;
using JustAnotherGitGui.ViewModels;
using JustAnotherGitGui.Views;
using neisep.NerdFonts;

namespace JustAnotherGitGui;

public sealed class Icons : FontCollectionBase
{
    public Icons()
    {
        if (!TryAddGlyphTypeface(NerdFont.OpenStream(), out _))
            throw new InvalidOperationException("Cannot load Symbols Nerd Font.");
    }
    public override Uri Key { get; } = new("fonts:NerdFont");
}

public partial class App : Application
{
    [STAThread]
    public static void Main(string[] args)
    {
        var builder = AppBuilder.Configure<App>().UsePlatformDetect()
            .ConfigureFonts(fonts => fonts.AddFontCollection(new Icons()))
            .LogToTrace();
        if (OperatingSystem.IsLinux())
        {
            // Avoid loading a GL driver for the 2D workspace. Keep the platform
            // renderer available for desktops where hardware acceleration wins.
            var x11 = new X11PlatformOptions { UseRetainedFramebuffer = true };
            if (Environment.GetEnvironmentVariable("JAGG_USE_GL") != "1")
                x11.RenderingMode = [X11RenderingMode.Software];
            // Keep the dark title bar on X11 even with a light window manager theme.
#pragma warning disable AVALONIA_X11_FORCE_CSD
            x11.ForceDrawnDecorations = true;
#pragma warning restore AVALONIA_X11_FORCE_CSD
            builder.With(x11).With(new CompositionOptions { UseRegionDirtyRectClipping = true });
        }
        builder.StartWithClassicDesktopLifetime(args);
    }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { Args: ["--demo" or "--demo-history"] } demo)
        {
            demo.MainWindow = new DemoWindow { DataContext = new DemoViewModel { FullHistory = demo.Args[0] == "--demo-history" } };
        }
        else if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = new MainViewModel(Storage.Default());
            var main = new MainWindow { DataContext = vm };
            main.Opened += async (_, _) => await vm.Start(desktop.Args?.FirstOrDefault());
            desktop.MainWindow = main;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
