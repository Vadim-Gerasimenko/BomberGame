using System;
using System.Collections.Generic;
using BomberGame.Models.Entity;

namespace BomberGame.Models.Engine;

public class Engine
{
    private const int DefaultGridSize = 13;

    private readonly int _gridSize;
    private readonly CellType[,] _grid;
    private readonly List<Player> _players;

    private readonly Random _random;
    public bool IsGameOver { get; private set; }

    public Engine(int gridSize = DefaultGridSize)
    {
        _gridSize = gridSize;
        _grid = new CellType[gridSize, gridSize];
        _players = (List<Player>)[];
        _random = new Random();

        InitializeGrid();
        InitializePlayers();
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
    
    public void Move(int playerIndex, Direction direction)
    {
        if (playerIndex < 0 || playerIndex >= _players.Count) return;
        if (IsGameOver) return;

        Player player = _players[playerIndex];
        if (!player.IsAlive) return;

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
    }

    private bool CanMoveTo(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return false;

        CellType cellType = _grid[x, y];
        return cellType == CellType.Empty;
    }

    public CellType GetCellType(int x, int y)
    {
        if (x < 0 || x >= _gridSize || y < 0 || y >= _gridSize)
            return CellType.Wall;

        return _grid[x, y];
    }
}