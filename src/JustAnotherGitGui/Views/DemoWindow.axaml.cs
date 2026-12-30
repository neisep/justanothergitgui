using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using JustAnotherGitGui.ViewModels;

namespace JustAnotherGitGui.Views;

public partial class DemoWindow : Window
{
    private DemoViewModel Model => (DemoViewModel)DataContext!;

    public DemoWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            Model.PropertyChanged += ModelChanged;
            ShowDiff();
            ArrangeHistory();
        };
        Closed += (_, _) => Model.PropertyChanged -= ModelChanged;
        SizeChanged += (_, args) =>
        {
            Sidebar.Width = Math.Clamp(args.NewSize.Width * 0.21, 238, 305);
            Details.Height = Math.Clamp(args.NewSize.Height * 0.09, 66, 106);
        };
        AddHandler(KeyDownEvent, Shortcut, RoutingStrategies.Tunnel);
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs args)
    {
        switch (args.PropertyName)
        {
            case nameof(Model.Split):
            case nameof(Model.Selected):
                ShowDiff();
                break;
            case nameof(Model.FullHistory):
            case nameof(Model.HistoryOpen):
                ArrangeHistory();
                break;
        }
    }

    private void ArrangeHistory()
    {
        Workspace.RowDefinitions[0].Height = Model.FullHistory ? new GridLength(0) : GridLength.Star;
        Workspace.RowDefinitions[1].Height = Model.FullHistory ? GridLength.Star : new GridLength(Model.HistoryOpen ? 184 : 42);
    }

    private void ShowDiff()
    {
        Diff.Content = Model.Selected is { } file ? DemoPatch.Render(file.Patch, Model.Split) : null;
        Diff.Offset = default;
    }

    private void Shortcut(object? sender, KeyEventArgs args)
    {
        if (args.KeyModifiers != KeyModifiers.Control) return;
        switch (args.Key)
        {
            case Key.L:
                Model.Sidebar = true;
                Subject.Focus();
                break;
            case Key.S when !Model.FullHistory: Model.ToggleStage(Model.Selected); break;
            case Key.Enter when Model.Sidebar: Model.Commit(); break;
            default: return;
        }
        args.Handled = true;
    }

    private void SelectFile(object? sender, RoutedEventArgs args)
    {
        if (sender is Button { DataContext: FileItem item }) Model.Select(item.File);
    }

    private void ToggleFile(object? sender, RoutedEventArgs args)
    {
        if (sender is Button { DataContext: FileItem item }) Model.ToggleStage(item.File);
    }

    private void ChooseRepo(object? sender, RoutedEventArgs args)
    {
        if (sender is MenuItem { Header: string name }) Model.Repository = name;
    }

    private void ChooseBranch(object? sender, RoutedEventArgs args)
    {
        if (sender is MenuItem { Header: string name }) Model.Branch = name;
    }
}
