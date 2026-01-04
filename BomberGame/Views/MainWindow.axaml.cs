using Avalonia.Controls;
using Avalonia.Input;
using BomberGame.Models.Enum;
using BomberGame.ViewModels;

namespace BomberGame.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void OnKeyDown(object? player, KeyEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            switch (e.Key)
            {
                case Key.W:
                    viewModel.MovePlayer(0, Direction.Up);
                    break;
                case Key.S:
                    viewModel.MovePlayer(0, Direction.Down);
                    break;
                case Key.A:
                    viewModel.MovePlayer(0, Direction.Left);
                    break;
                case Key.D:
                    viewModel.MovePlayer(0, Direction.Right);
                    break;
                case Key.Space:
                    viewModel.PlantBomb(0);
                    break;
                    
                case Key.Up:
                    viewModel.MovePlayer(1, Direction.Up);
                    break;
                case Key.Down:
                    viewModel.MovePlayer(1, Direction.Down);
                    break;
                case Key.Left:
                    viewModel.MovePlayer(1, Direction.Left);
                    break;
                case Key.Right:
                    viewModel.MovePlayer(1, Direction.Right);
                    break;
                case Key.Enter:
                    viewModel.PlantBomb(1);
                    break;
                    
                case Key.R:
                    viewModel.RestartGame();
                    break;
            }
        }
    }
}