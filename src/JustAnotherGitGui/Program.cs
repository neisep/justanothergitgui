using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Fonts;
using Avalonia.Rendering.Composition;
using Avalonia.Styling;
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
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avalonia 12 applies the native dark title bar itself on Windows 11 and later.
            if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 19041) &&
                !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
                Window.WindowOpenedEvent.AddClassHandler<Window>(SetWindows10TitleBar);

            Window window;
            if (desktop.Args is ["--demo" or "--demo-history"])
            {
                var demo = new DemoViewModel { FullHistory = desktop.Args[0] == "--demo-history" };
                window = new DemoWindow { DataContext = demo };
            }
            else
            {
                var vm = new MainViewModel(Storage.Default());
                window = new MainWindow { DataContext = vm };
                window.Opened += async (_, _) => await vm.Start(desktop.Args?.FirstOrDefault());
            }
            if (window.Screens.Primary is { } screen)
            {
                var area = screen.WorkingArea.Size.ToSize(screen.Scaling);
                if (window.Width >= area.Width || window.Height >= area.Height)
                {
                    // Set usable restore bounds before maximizing. Leave room for the native frame.
                    window.Width = Math.Clamp(Math.Floor(area.Width * 0.9), window.MinWidth, window.Width);
                    window.Height = Math.Clamp(Math.Floor(area.Height * 0.9), window.MinHeight, window.Height);
                    window.WindowState = WindowState.Maximized;
                }
            }
            desktop.MainWindow = window;
        }
        base.OnFrameworkInitializationCompleted();
    }

    private static void SetWindows10TitleBar(Window window, RoutedEventArgs args)
    {
        if (window.RequestedThemeVariant != ThemeVariant.Dark ||
            window.TryGetPlatformHandle() is not { HandleDescriptor: "HWND" } handle)
            return;

        const int useImmersiveDarkMode = 20;
        int enabled = 1;
        var result = DwmSetWindowAttribute(handle.Handle, useImmersiveDarkMode, in enabled, sizeof(int));
        if (result < 0)
            System.Diagnostics.Trace.TraceWarning($"Windows declined dark title bar (0x{result:X8}).");
    }

    [DllImport("dwmapi.dll", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int DwmSetWindowAttribute(nint window, int attribute, in int value, int size);
}
