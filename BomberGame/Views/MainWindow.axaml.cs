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
        if (DataContext is RootViewModel { CurrentView: GameViewModel { IsGameOverVisible: false } gameVm })
            gameVm.OnKeyDown(e);
    }

    private void OnKeyUp(object? sender, KeyEventArgs e)
    {
        if (DataContext is RootViewModel { CurrentView: GameViewModel { IsGameOverVisible: false } gameVm })
            gameVm.OnKeyUp(e);
    }
}