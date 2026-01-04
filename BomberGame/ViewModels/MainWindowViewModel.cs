using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using Avalonia.Threading;
using BomberGame.Models.Engine;
using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private const int GridSize = 13;
    private const int CellSize = 40;

    private Engine _engine;
    private DispatcherTimer _timer;
    private string _gameStatus = "";
    private string _playerScore = "";
    
    public ObservableCollection<CellViewModel> Cells { get; } = [];

    public string GameStatus
    {
        get => _gameStatus;
        set => this.RaiseAndSetIfChanged(ref _gameStatus, value);
    }

    public string PlayerScore
    {
        get => _playerScore;
        set => this.RaiseAndSetIfChanged(ref _playerScore, value);
    }

    public MainWindowViewModel()
    {
        _engine = new Engine(GridSize);
        SubscribeToEngineEvents();

        InitializeGrid();
        StartGameLoop();
    }

    private void OnGameOver()
    {
        _timer?.Stop();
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
    }

    public void Restart()
    {
        _engine = new Engine(GridSize);
        SubscribeToEngineEvents();
        InitializeGrid();
        StartGameLoop();
        GameStatus = "Игра перезапущена!";
    }

    public void PlantBomb(int playerIndex)
    {
        _engine.PlantBomb(playerIndex);
        UpdateGrid();
    }

    private void StartGameLoop()
    {
        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };

        timer.Tick += (s, e) => UpdateGame();
        timer.Start();
    }

    private void UpdateGame()
    {
        _engine.Update();
        UpdateGrid();
    }

    private void SubscribeToEngineEvents()
    {
        _engine.WhenAnyValue(x => x.GameStatus)
            .Subscribe(status => GameStatus = status);

        _engine.WhenAnyValue(x => x.Score)
            .Subscribe(score => PlayerScore = score);

        _engine.WhenAnyValue(x => x.IsGameOver)
            .Where(isOver => isOver)
            .Subscribe(_ => OnGameOver());
    }
}