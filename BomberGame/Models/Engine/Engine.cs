using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Threading;
using BomberGame.Models.Entity;
using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.Models.Engine;

public class Engine : ReactiveObject
{
    private const int DefaultGridSize = 13;

    private readonly int _gridSize;
    private readonly CellType[,] _grid;
    private readonly List<Player> _players;

    private readonly List<Bomb> _bombs = [];
    private readonly List<Cell> _explosions = [];
    private DispatcherTimer? _gameTimer;

    private readonly Random _random;
    public bool IsGameOver { get; private set; }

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

    public Engine(int gridSize = DefaultGridSize)
    {
        _gridSize = gridSize;
        _grid = new CellType[gridSize, gridSize];
        _players = (List<Player>)[];
        _random = new Random();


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
        Player player1 = new Player
        {
            Name = "Player 1",
            X = 1,
            Y = 1,
            Type = CellType.Player1
        };

        Player player2 = new Player
        {
            Name = "Player 2",
            X = _gridSize - 2,
            Y = _gridSize - 2,
            Type = CellType.Player2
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
        if (IsGameOver) return;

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

        if (!CanMoveTo(newX, newY))
        {
            return;
        }

        _grid[player.X, player.Y] = CellType.Empty;

        player.X = newX;
        player.Y = newY;
        _grid[newX, newY] = player.Type;

        player.LastMoveTime = DateTime.Now;
    }

    private bool CanMoveTo(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return false;

        CellType cellType = _grid[x, y];
        return cellType is CellType.Empty or CellType.Explosion;
    }

    public CellType GetCellType(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return CellType.Wall;

        return _grid[x, y];
    }

    public void PlantBomb(int playerIndex)
    {
        if (playerIndex < 0 || playerIndex >= _players.Count) return;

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

        UpdateGameStatus($"{player.Name} поставил бомбу!");
        StartGameTimer();
    }

    private void AddExplosion(int x, int y)
    {
        _explosions.Add(new Cell
        {
            X = x,
            Y = y,
            Type = CellType.Explosion,
            Tag = DateTime.Now
        });

        _grid[x, y] = CellType.Explosion;
    }

    private void ExplodeBomb(Bomb bomb)
    {
        AddExplosion(bomb.X, bomb.Y);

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

            if (cellType is CellType.Wall or CellType.DestructibleWall)
            {
                if (cellType == CellType.DestructibleWall)
                {
                    _grid[x, y] = CellType.Empty;
                    AddExplosion(x, y);
                }

                break;
            }

            AddExplosion(x, y);
        }
    }

    private void UpdateExplosions()
    {
        var now = DateTime.Now;
        var expiredExplosions = _explosions
            .Where(e => (now - (DateTime)e.Tag!).TotalSeconds > 1)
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
        UpdateBombs();
        UpdateExplosions();
        CheckPlayerDeaths();
        UpdateScoreDisplay();
        CheckGameOver();
    }

    private void CheckPlayerDeaths()
    {
        foreach (var player in _players.Where(p => p.IsAlive))
        {
            if (_grid[player.X, player.Y] != CellType.Explosion ||
                (DateTime.Now - player.LastHitTime).TotalSeconds < 1.0)
                continue;

            player.Lives--;
            player.LastHitTime = DateTime.Now;

            UpdateGameStatus($"{player.Name} получил удар! Жизней: {player.Lives}");
            UpdateScoreDisplay();

            if (player.IsAlive) continue;

            _grid[player.X, player.Y] = CellType.Empty;
            UpdateGameStatus($"{player.Name} погиб!");
        }
    }

    private void UpdateScoreDisplay()
    {
        var player1 = _players[0];
        var player2 = _players[1];
        Score = $"P1: {player1.Lives} ❤ | P2: {player2.Lives} ❤";
    }

    private void CheckGameOver()
    {
        var alivePlayers = _players.Where(p => p.IsAlive).ToList();

        if (alivePlayers.Count > 1) return;

        IsGameOver = true;
        _gameTimer?.Stop();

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