using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using BomberGame.Models.Entity;
using BomberGame.Models.Enum;
using BomberGame.Models.Settings;
using ReactiveUI;

namespace BomberGame.Models.Engine;

public class Engine : ReactiveObject
{
    private readonly GameSettings _settings;

    private readonly int _gridSize;
    private readonly CellType[,] _grid;
    private readonly List<Player> _players = new();

    private readonly List<Bomb> _bombs = [];
    private readonly Dictionary<(int x, int y), PowerUp> _powerUps = new();

    private readonly List<Cell> _explosions = [];
    private DispatcherTimer? _gameTimer;

    private readonly Random _random = new Random();

    private bool _isPaused;

    public bool IsPaused
    {
        get => _isPaused;
        set
        {
            if (_isPaused != value)
            {
                _isPaused = value;
                this.RaisePropertyChanged();
                this.RaisePropertyChanged(nameof(IsGameRunning));
            }
        }
    }

    public bool IsGameRunning => !IsGameOver && !IsPaused;
    private bool _isGameOver;

    public bool IsGameOver
    {
        get => _isGameOver;
        private set
        {
            if (_isGameOver != value)
            {
                _isGameOver = value;
                this.RaisePropertyChanged();
            }
        }
    }

    private string _gameStatus = "";

    public string GameStatus
    {
        get => _gameStatus;
        private set => this.RaiseAndSetIfChanged(ref _gameStatus, value);
    }

    private string _score = "";

    public string Score
    {
        get => _score;
        private set => this.RaiseAndSetIfChanged(ref _score, value);
    }

    private void UpdateGameStatus(string message)
    {
        GameStatus = message;
    }

    public Engine(GameSettings? settings = null)
    {
        _settings = settings ?? new GameSettings();
        _gridSize = _settings.GridSize;
        _grid = new CellType[_gridSize, _gridSize];

        InitializeGrid();
        InitializePlayers();
        UpdateScoreDisplay();
    }

    private void InitializeGrid()
    {
        for (int y = 0; y < _gridSize; y++)
        for (int x = 0; x < _gridSize; x++)
            _grid[x, y] = CellType.Empty;

        for (int i = 0; i < _gridSize; i++)
        {
            _grid[i, 0] = CellType.Wall;
            _grid[i, _gridSize - 1] = CellType.Wall;
            _grid[0, i] = CellType.Wall;
            _grid[_gridSize - 1, i] = CellType.Wall;
        }

        for (int y = 2; y < _gridSize - 2; y += 2)
        for (int x = 2; x < _gridSize - 2; x += 2)
            _grid[x, y] = CellType.Wall;

        for (int y = 1; y < _gridSize - 1; y++)
        {
            for (int x = 1; x < _gridSize - 1; x++)
            {
                if ((x == 1 && y == 1) ||
                    (x == 1 && y == 2) ||
                    (x == 2 && y == 1) ||
                    (x == _gridSize - 2 && y == _gridSize - 2) ||
                    (x == _gridSize - 2 && y == _gridSize - 3) ||
                    (x == _gridSize - 3 && y == _gridSize - 2))
                    continue;

                if (_grid[x, y] == CellType.Empty &&
                    !(x % 2 == 0 && y % 2 == 0) &&
                    _random.Next(0, 100) < 40)
                {
                    _grid[x, y] = CellType.DestructibleWall;
                }
            }
        }
    }

    private void InitializePlayers()
    {
        _players.Clear();
        Player player1 = new Player
        {
            Name = _settings.Player1Name,
            X = 1,
            Y = 1,
            Type = CellType.Player1,
            Lives = _settings.InitialLives,
            InitialBombDamage = _settings.InitialBombDamage,
            InitialExplosionRadius = _settings.InitialExplosionRadius,
            InitialMoveDelay = _settings.InitialMoveDelay,
            InitialMaxBombs = _settings.InitialMaxBombs,
            InitialMaxPowerUps = _settings.InitialMaxPowerUps
        };

        Player player2 = new Player
        {
            Name = _settings.Player2Name,
            X = _gridSize - 2,
            Y = _gridSize - 2,
            Type = CellType.Player2,
            Lives = _settings.InitialLives,
            InitialBombDamage = _settings.InitialBombDamage,
            InitialExplosionRadius = _settings.InitialExplosionRadius,
            InitialMoveDelay = _settings.InitialMoveDelay,
            InitialMaxBombs = _settings.InitialMaxBombs,
            InitialMaxPowerUps = _settings.InitialMaxPowerUps
        };

        _players.Add(player1);
        _players.Add(player2);

        _grid[player1.X, player1.Y] = player1.Type;
        _grid[player2.X, player2.Y] = player2.Type;
    }

    public Player GetPlayer(int index) => _players[index];

    public void MovePlayer(int playerIndex, Direction direction)
    {
        if (playerIndex < 0 || playerIndex >= _players.Count) return;
        if (IsGameOver || IsPaused) return;

        Player player = _players[playerIndex];
        if (!player.IsAlive) return;

        var timeSinceLastMove = (DateTime.Now - player.LastMoveTime).TotalMilliseconds;
        if (timeSinceLastMove < player.MoveDelay)
            return;

        int newX = player.X;
        int newY = player.Y;

        switch (direction)
        {
            case Direction.Up: newY--; break;
            case Direction.Down: newY++; break;
            case Direction.Left: newX--; break;
            case Direction.Right: newX++; break;
        }

        if (!CanMoveTo(newX, newY)) return;

        _grid[player.X, player.Y] = CellType.Empty;

        player.X = newX;
        player.Y = newY;

        CheckPowerUpPickup(player);
        _grid[newX, newY] = player.Type;

        player.LastMoveTime = DateTime.Now;
    }

    private bool CanMoveTo(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return false;

        CellType cellType = _grid[x, y];
        return cellType is CellType.Empty or CellType.Explosion or CellType.PowerUp;
    }

    public CellType GetCellType(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return CellType.Wall;

        return _grid[x, y];
    }

    public void PlantBomb(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= _players.Count || IsPaused) return;

        var player = _players[playerIndex];
        if (!player.IsAlive) return;

        if (_grid[player.X, player.Y] == CellType.Bomb)
            return;

        var activeBombs = _bombs.Count(bomb => bomb.OwnerId == player.Id);
        if (activeBombs >= player.MaxBombs) return;

        var bomb = new Bomb
        {
            X = player.X,
            Y = player.Y,
            Radius = player.ExplosionRadius,
            OwnerId = player.Id,
            Damage = player.BombDamage,
            PlantedAt = DateTime.Now
        };

        _bombs.Add(bomb);
        _grid[bomb.X, bomb.Y] = CellType.Bomb;

        if (_powerUps.TryGetValue((player.X, player.Y), out var powerUp) && powerUp.IsActive)
            _powerUps.Remove((player.X, player.Y));

        UpdateGameStatus($"{player.Name} поставил бомбу!");
        StartGameTimer();
    }

    private void AddExplosion(int x, int y, Guid? bombOwnerId = null)
    {
        _explosions.Add(new Cell
        {
            X = x,
            Y = y,
            Type = CellType.Explosion,
            Tag = DateTime.Now,
            BombOwnerId = bombOwnerId
        });
        _grid[x, y] = CellType.Explosion;
    }

    private void ExplodeBomb(Bomb bomb)
    {
        if (_powerUps.ContainsKey((bomb.X, bomb.Y)))
            _powerUps.Remove((bomb.X, bomb.Y));

        AddExplosion(bomb.X, bomb.Y, bomb.OwnerId);

        ExplodeDirection(bomb, 1, 0);
        ExplodeDirection(bomb, -1, 0);
        ExplodeDirection(bomb, 0, 1);
        ExplodeDirection(bomb, 0, -1);

        if (_grid[bomb.X, bomb.Y] == CellType.Bomb)
            _grid[bomb.X, bomb.Y] = CellType.Empty;
    }

    private void ExplodeDirection(Bomb bomb, int dx, int dy)
    {
        for (int i = 1; i <= bomb.Radius; i++)
        {
            int x = bomb.X + dx * i;
            int y = bomb.Y + dy * i;

            if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize) break;

            var cellType = _grid[x, y];
            if (cellType == CellType.Wall) break;

            if (_powerUps.ContainsKey((x, y)))
                _powerUps.Remove((x, y));

            if (cellType != CellType.DestructibleWall)
                AddExplosion(x, y, bomb.OwnerId);
            else
            {
                _grid[x, y] = CellType.Empty;
                AddExplosion(x, y, bomb.OwnerId);

                if (_random.Next(100) < _settings.PowerUpSpawnChance)
                    SpawnRandomPowerUp(x, y);
                break;
            }
        }
    }

    private void UpdateExplosions()
    {
        var expiredExplosions = _explosions
            .Where(e => (DateTime.Now - (DateTime)e.Tag!).TotalSeconds > 1)
            .ToList();

        foreach (var explosion in expiredExplosions)
        {
            _explosions.Remove(explosion);

            if (_grid[explosion.X, explosion.Y] != CellType.Explosion) continue;

            var playerHere = _players.FirstOrDefault(p =>
                p.IsAlive && p.X == explosion.X && p.Y == explosion.Y);

            if (playerHere != null)
                _grid[explosion.X, explosion.Y] = playerHere.Type;
            else
                _grid[explosion.X, explosion.Y] = CellType.Empty;
        }
    }

    private void UpdateBombs()
    {
        var bombsToExplode = new List<Bomb>();

        foreach (var bomb in _bombs)
        {
            var elapsed = (DateTime.Now - bomb.PlantedAt).TotalSeconds;
            bomb.Timer = 3 - (int)elapsed;

            if (elapsed > 2.0 && elapsed % 0.4 < 0.2)
                _grid[bomb.X, bomb.Y] = CellType.BlinkingBomb;
            else
                _grid[bomb.X, bomb.Y] = CellType.Bomb;

            if (elapsed >= 3)
                bombsToExplode.Add(bomb);
        }

        foreach (var bomb in bombsToExplode)
        {
            ExplodeBomb(bomb);
            _bombs.Remove(bomb);
        }
    }

    public void Update()
    {
        if (IsGameOver || IsPaused) return;

        UpdateBombs();
        UpdateExplosions();
        CheckPlayerDeaths();
        UpdatePowerUps();
        UpdateScoreDisplay();
        CheckGameOver();
    }

    public void TogglePause()
    {
        if (IsGameOver) return;
        IsPaused = !IsPaused;
        UpdateGameStatus(IsPaused ? "Игра на паузе" : "Игра продолжается");
    }

    private void UpdatePowerUps()
    {
        foreach (var player in _players)
        {
            player.CleanupExpiredPowerUps();
        }

        UpdatePowerUpStatus();
    }

    private void UpdatePowerUpStatus()
    {
        string powerUpInfo =
            $"{_players[0].Name}: {_players[0].GetActivePowerUpsString()} | {_players[1].Name}: {_players[1].GetActivePowerUpsString()}";
    }

    private void CheckPowerUpPickup(Player player)
    {
        if (!_powerUps.TryGetValue((player.X, player.Y), out var powerUp) || !powerUp.IsActive) return;

        if (powerUp.Type == PowerUpType.Life && player.Lives >= 3)
        {
            UpdateGameStatus($"{player.Name} не может подобрать доп. жизнь!");
            _powerUps.Remove((player.X, player.Y));
            _grid[player.X, player.Y] = player.Type;
            return;
        }

        if (powerUp.Type != PowerUpType.Life && !player.CanAddPowerUp)
        {
            UpdateGameStatus($"{player.Name} не может подобрать бустер '{powerUp.DisplayName}'!");
            _powerUps.Remove((player.X, player.Y));
            _grid[player.X, player.Y] = player.Type;
            return;
        }

        player.AddPowerUp(powerUp);
        powerUp.IsActive = false;
        _powerUps.Remove((player.X, player.Y));

        _grid[player.X, player.Y] = player.Type;

        string durationText = powerUp.Type == PowerUpType.Life ? "" : $" на {powerUp.DurationSeconds} секунд!";
        UpdateGameStatus($"{player.Name} подобрал {powerUp.DisplayName}{durationText}!");
    }

    private void SpawnPowerUp(int x, int y, PowerUpType type)
    {
        var powerUp = new PowerUp
        {
            X = x,
            Y = y,
            Type = type,
            DurationSeconds = GetPowerUpDuration(type)
        };
        _powerUps[(x, y)] = powerUp;
        _grid[x, y] = CellType.PowerUp;
    }

    private double GetPowerUpDuration(PowerUpType type)
    {
        return type switch
        {
            PowerUpType.Speed => 10.0,
            PowerUpType.BombCount => 20.0,
            PowerUpType.ExplosionRadius => 12.0,
            PowerUpType.BombDamage => 8.0,
            PowerUpType.Life => 0,
            _ => 10.0
        };
    }

    private void SpawnRandomPowerUp(int x, int y)
    {
        if (!_settings.EnablePowerUps || _random.Next(100) >= _settings.PowerUpSpawnChance)
            return;

        var weightedTypes = new List<PowerUpType>
        {
            PowerUpType.Speed, PowerUpType.Speed, PowerUpType.Speed,
            PowerUpType.BombCount, PowerUpType.BombCount,
            PowerUpType.ExplosionRadius, PowerUpType.ExplosionRadius,
            PowerUpType.BombDamage,
            PowerUpType.Life
        };
        SpawnPowerUp(x, y, weightedTypes[_random.Next(weightedTypes.Count)]);
    }

    public PowerUpType? GetPowerUpAt(int x, int y)
    {
        return _powerUps.TryGetValue((x, y), out var powerUp) && powerUp.IsActive ? powerUp.Type : null;
    }

    private void CheckPlayerDeaths()
    {
        foreach (var player in _players.Where(p => p.IsAlive))
        {
            if (_grid[player.X, player.Y] != CellType.Explosion ||
                (DateTime.Now - player.LastHitTime).TotalSeconds < 1.0)
                continue;

            var explosion = _explosions.FirstOrDefault(e => e.X == player.X && e.Y == player.Y);
            int damage = 1;

            if (explosion != null && explosion.BombOwnerId.HasValue)
            {
                var bombOwner = _players.FirstOrDefault(p => p.Id == explosion.BombOwnerId.Value);
                if (bombOwner != null)
                    damage = bombOwner.BombDamage;
            }

            player.Lives = Math.Max(player.Lives - damage, 0);
            player.LastHitTime = DateTime.Now;

            UpdateGameStatus($"{player.Name} получил урон в размере {damage}! Жизней: {player.Lives}");
            UpdateScoreDisplay();

            if (player.IsAlive) continue;

            _grid[player.X, player.Y] = CellType.Empty;
            UpdateGameStatus($"{player.Name} погиб!");
        }
    }

    private void UpdateScoreDisplay()
    {
        Score = $"{_players[0].Name}: {_players[0].Lives}❤️ | {_players[1].Name}: {_players[1].Lives}❤️";
    }

    private void CheckGameOver()
    {
        if (IsGameOver) return;

        var alivePlayers = _players.Where(p => p.IsAlive).ToList();
        if (alivePlayers.Count > 1) return;

        IsGameOver = true;

        var message = alivePlayers.Count == 1
            ? $"Победитель: {alivePlayers[0].Name}!"
            : "Ничья!";
        UpdateGameStatus($"Игра окончена! {message}");
    }

    private void StartGameTimer()
    {
        if (_gameTimer != null) return;

        _gameTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };

        _gameTimer.Tick += (s, e) => Update();
        _gameTimer.Start();
    }
}