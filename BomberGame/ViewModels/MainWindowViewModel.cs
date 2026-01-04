using System.Collections.ObjectModel;
using BomberGame.Models.Engine;
using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private const int GridSize = 13;
    private const int CellSize = 40;

    private Engine _engine;
    private string _gameStatus = "Игра началась!";

    public ObservableCollection<CellViewModel> Cells { get; } = [];

    public string GameStatus
    {
        get => _gameStatus;
        set => this.RaiseAndSetIfChanged(ref _gameStatus, value);
    }

    public MainWindowViewModel()
    {
        _engine = new Engine(GridSize);
        InitializeGrid();
    }

    private void InitializeGrid()
    {
        Cells.Clear();

        for (int y = 0; y < GridSize; y++)
        {
            for (int x = 0; x < GridSize; x++)
            {
                Cells.Add(new CellViewModel
                {
                    X = x,
                    Y = y,
                    Size = CellSize,
                    Type = _engine.GetCellType(x, y)
                });
            }
        }
    }

    public void MovePlayer(int playerIndex, Direction direction)
    {
        _engine.MovePlayer(playerIndex, direction);
        UpdateGrid();
    }

    private void UpdateGrid()
    {
        for (int y = 0; y < GridSize; y++)
        {
            for (int x = 0; x < GridSize; x++)
                Cells[y * GridSize + x].Type = _engine.GetCellType(x, y);
        }

        var player1 = _engine.GetPlayer(0);
        var player2 = _engine.GetPlayer(1);
        GameStatus = $"Игрок 1: ({player1.X},{player1.Y}) | Игрок 2: ({player2.X},{player2.Y})";
    }

    public void RestartGame()
    {
        _engine = new Engine(GridSize);
        InitializeGrid();
        GameStatus = "Игра перезапущена!";
    }
}