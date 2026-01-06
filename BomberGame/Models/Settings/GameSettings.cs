using System;
using ReactiveUI;

namespace BomberGame.Models.Settings;

public class GameSettings : ReactiveObject
{
    private int _gridSize = 13;
    private int _cellSize = 35;

    private string _player1Name = "Player 1";
    private string _player2Name = "Player 2";
    
    private int _initialLives = 3;
    private int _initialBombDamage = 1;
    private int _initialExplosionRadius = 1;
    private double _initialMoveDelay = 300;
    private int _initialMaxBombs = 3;
    private int? _initialMaxPowerUps = 3;
    
    private bool _enablePowerUps = true;
    private double _powerUpSpawnChance = 40;
    
    public int GridSize 
    {
        get => _gridSize;
        set => this.RaiseAndSetIfChanged(ref _gridSize, Math.Max(9, Math.Min(25, value)));
    }
    
    public int CellSize 
    {
        get => _cellSize;
        set => this.RaiseAndSetIfChanged(ref _cellSize, Math.Max(20, Math.Min(80, value)));
    }
    
    public string Player1Name
    {
        get => _player1Name;
        set => this.RaiseAndSetIfChanged(ref _player1Name, value);
    }
    
    public string Player2Name
    {
        get => _player2Name;
        set => this.RaiseAndSetIfChanged(ref _player2Name, value);
    }
    
    public int InitialLives
    {
        get => _initialLives;
        set => this.RaiseAndSetIfChanged(ref _initialLives, Math.Max(1, Math.Min(10, value)));
    }
    
    public int InitialBombDamage
    {
        get => _initialBombDamage;
        set => this.RaiseAndSetIfChanged(ref _initialBombDamage, Math.Max(1, Math.Min(5, value)));
    }
    
    public int InitialExplosionRadius
    {
        get => _initialExplosionRadius;
        set => this.RaiseAndSetIfChanged(ref _initialExplosionRadius, Math.Max(1, Math.Min(5, value)));
    }
    
    public double InitialMoveDelay
    {
        get => _initialMoveDelay;
        set => this.RaiseAndSetIfChanged(ref _initialMoveDelay, Math.Max(50, Math.Min(1000, value)));
    }
    
    public int InitialMaxBombs
    {
        get => _initialMaxBombs;
        set => this.RaiseAndSetIfChanged(ref _initialMaxBombs, Math.Max(1, Math.Min(10, value)));
    }
    
    public int? InitialMaxPowerUps
    {
        get => _initialMaxPowerUps;
        set => this.RaiseAndSetIfChanged(
            ref _initialMaxPowerUps, 
            _initialMaxPowerUps == null ? null : Math.Max(1, Math.Min(10, (int)value))
            );
    }
    
    public bool EnablePowerUps
    {
        get => _enablePowerUps;
        set => this.RaiseAndSetIfChanged(ref _enablePowerUps, value);
    }
    
    public double PowerUpSpawnChance
    {
        get => _powerUpSpawnChance;
        set => this.RaiseAndSetIfChanged(ref _powerUpSpawnChance, Math.Max(0, Math.Min(100, value)));
    }
    
    public void ResetToDefaults()
    {
        Player1Name = "Player 1";
        Player2Name = "Player 2";
        GridSize = 13;
        CellSize = 35;
        InitialLives = 3;
        InitialBombDamage = 1;
        InitialExplosionRadius = 1;
        InitialMoveDelay = 300;
        InitialMaxBombs = 3;
        EnablePowerUps = true;
        PowerUpSpawnChance = 40;
    }
    
    public GameSettings Clone()
    {
        return new GameSettings
        {
            GridSize = this.GridSize,
            CellSize = this.CellSize,
            Player1Name = this.Player1Name,
            Player2Name = this.Player2Name,
            InitialLives = this.InitialLives,
            InitialBombDamage = this.InitialBombDamage,
            InitialExplosionRadius = this.InitialExplosionRadius,
            InitialMoveDelay = this.InitialMoveDelay,
            InitialMaxBombs = this.InitialMaxBombs,
            EnablePowerUps = this.EnablePowerUps,
            PowerUpSpawnChance = this.PowerUpSpawnChance
        };
    }
}