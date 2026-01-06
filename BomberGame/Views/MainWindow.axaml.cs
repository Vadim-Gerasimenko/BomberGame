using Avalonia.Controls;
using Avalonia.Input;
using BomberGame.ViewModels;

namespace BomberGame.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is RootViewModel root && root.CurrentView is GameViewModel { IsGameOverVisible: false } gameVm)
            gameVm.OnKeyDown(e);
    }
}