using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using Avalonia.Input;
using Avalonia.Threading;
using BomberGame.Models.Engine;
using BomberGame.Models.Entity;
using BomberGame.Models.Enum;
using BomberGame.Models.Settings;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class GameViewModel : ViewModelBase, IPageViewModel, IKeyboardHandler
{
    private readonly RootViewModel _root;
    private readonly GameSettings _gameSettings;
    
    private readonly InputManager _inputManager = new();
    private DispatcherTimer _inputTimer;
    
    public void ExitToMenu() => _root.ShowMenu();

    private bool _isGameOverVisible;
    private string _gameOverText = "";
    
    public int GridSize => _gameSettings.GridSize;
    public int CellSize => _gameSettings.CellSize;

    public bool IsGameOverVisible
    {
        get => _isGameOverVisible;
        set => this.RaiseAndSetIfChanged(ref _isGameOverVisible, value);
    }

    public string GameOverText
    {
        get => _gameOverText;
        set => this.RaiseAndSetIfChanged(ref _gameOverText, value);
    }

    private bool _isPauseMenuVisible;
    private string _pauseText = "Игра приостановлена";

    public string PauseText
    {
        get => _pauseText;
        set => this.RaiseAndSetIfChanged(ref _pauseText, value);
    }

    public bool IsPauseMenuVisible
    {
        get => _isPauseMenuVisible;
        set => this.RaiseAndSetIfChanged(ref _isPauseMenuVisible, value);
    }

    public ReactiveCommand<Unit, Unit> PlayAgainCommand { get; }
    public ReactiveCommand<Unit, Unit> ExitCommand { get; }

    public ReactiveCommand<Unit, Unit> PauseCommand { get; }
    public ReactiveCommand<Unit, Unit> ResumeCommand { get; }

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

    private string _player1PowerUps = "";

    public string Player1PowerUps
    {
        get => _player1PowerUps;
        set => this.RaiseAndSetIfChanged(ref _player1PowerUps, value);
    }

    private string _player2PowerUps = "";

    public string Player2PowerUps
    {
        get => _player2PowerUps;
        set => this.RaiseAndSetIfChanged(ref _player2PowerUps, value);
    }

    public GameViewModel(RootViewModel root, GameSettings? settings = null)
    {
        _root = root;
        _gameSettings = settings ?? new GameSettings();
        _engine = new Engine(_gameSettings);

        PauseCommand = ReactiveCommand.Create(TogglePause);
        ResumeCommand = ReactiveCommand.Create(() =>
        {
            IsPauseMenuVisible = false;
            if (_engine.IsPaused)
                _engine.TogglePause();
        });

        PlayAgainCommand = ReactiveCommand.Create(() =>
        {
            IsGameOverVisible = false;
            IsPauseMenuVisible = false;
            Restart();
        });

        ExitCommand = ReactiveCommand.Create(() =>
        {
            IsGameOverVisible = false;
            IsPauseMenuVisible = false;
            _root.ShowMenu();
        });

        SubscribeToEngineEvents();
        InitializeGrid();
        StartInputRegister();
        StartGameLoop();
    }

    private void StartInputRegister()
    {
        _inputTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(16)
        };
        _inputTimer.Tick += ProcessInput;
        _inputTimer.Start();
    }

    public void OnKeyDown(KeyEventArgs e)
    {
        _inputManager.KeyDown(e.Key);
    }

    public void OnKeyUp(KeyEventArgs e)
    {
        _inputManager.KeyUp(e.Key);
    }

    private void ProcessInput(object? sender, EventArgs e)
    {
        if (_isGameOverVisible || _engine.IsPaused) return;

        if (_inputManager.IsKeyPressed(Key.W))
            MovePlayer(0, Direction.Up);
        if (_inputManager.IsKeyPressed(Key.S))
            MovePlayer(0, Direction.Down);
        if (_inputManager.IsKeyPressed(Key.A))
            MovePlayer(0, Direction.Left);
        if (_inputManager.IsKeyPressed(Key.D))
            MovePlayer(0, Direction.Right);
        if (_inputManager.IsKeyPressed(Key.Space))
            PlantBomb(0);
    
        if (_inputManager.IsKeyPressed(Key.Up))
            MovePlayer(1, Direction.Up);
        if (_inputManager.IsKeyPressed(Key.Down))
            MovePlayer(1, Direction.Down);
        if (_inputManager.IsKeyPressed(Key.Left))
           MovePlayer(1, Direction.Left);
        if (_inputManager.IsKeyPressed(Key.Right))
            MovePlayer(1, Direction.Right);
        if (_inputManager.IsKeyPressed(Key.Enter))
            PlantBomb(1);
    }

    private void OnGameOver()
    {
        _inputTimer.Stop();
        _timer?.Stop();
        _inputManager.Clear();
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

    private void MovePlayer(int playerIndex, Direction direction)
    {
        _engine.MovePlayer(playerIndex, direction);
        UpdateGrid();
    }

    private void PlantBomb(int playerIndex)
    {
        _engine.PlantBomb(playerIndex);
        UpdateGrid();
    }

    private void UpdateGrid()
    {
        for (int y = 0; y < GridSize; y++)
        {
            for (int x = 0; x < GridSize; x++)
            {
                var cell = Cells[y * GridSize + x];
                cell.Type = _engine.GetCellType(x, y);
                cell.PowerType = _engine.GetPowerUpAt(x, y);
            }
        }
    }

    private void Restart()
    {
        _engine = new Engine(_gameSettings);
        IsPauseMenuVisible = false;
        IsGameOverVisible = false;

        Cells.Clear();
        SubscribeToEngineEvents();
        InitializeGrid();
        StartInputRegister();
        StartGameLoop();
        
        GameStatus = "Игра перезапущена!";
        UpdatePowerUpDisplay();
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
        UpdatePowerUpDisplay();
    }

    private void UpdatePowerUpDisplay()
    {
        Player1PowerUps = _engine.GetPlayer(0).GetActivePowerUpsString();
        Player2PowerUps = _engine.GetPlayer(1).GetActivePowerUpsString();
    }

    private void SubscribeToEngineEvents()
    {
        _engine.WhenAnyValue(e => e.IsGameOver)
            .Where(x => x)
            .Delay(TimeSpan.FromSeconds(1), RxApp.MainThreadScheduler)
            .Subscribe(_ => ShowGameOver());

        _engine.WhenAnyValue(e => e.IsPaused)
            .Subscribe(isPaused =>
            {
                if (isPaused && !_engine.IsGameOver)
                {
                    IsPauseMenuVisible = true;
                }
            });

        _engine.WhenAnyValue(x => x.GameStatus)
            .Subscribe(status => GameStatus = status);

        _engine.WhenAnyValue(x => x.Score)
            .Subscribe(score => PlayerScore = score);

        _engine.WhenAnyValue(x => x.IsGameOver)
            .Where(isOver => isOver)
            .Subscribe(_ => OnGameOver());
    }

    private void TogglePause()
    {
        if (_engine.IsGameOver) return;
        _engine.TogglePause();

        if (!_engine.IsPaused)
            IsPauseMenuVisible = false;
    }

    private void ShowGameOver()
    {
        var alivePlayers = new List<Player>();
        for (int i = 0; i < 2; i++)
        {
            var player = _engine.GetPlayer(i);
            if (player.IsAlive)
                alivePlayers.Add(player);
        }

        GameOverText = alivePlayers.Count == 1 ? $"Победитель: {alivePlayers[0].Name}!" : "Ничья!";
        IsPauseMenuVisible = false;
        IsGameOverVisible = true;
    }
}