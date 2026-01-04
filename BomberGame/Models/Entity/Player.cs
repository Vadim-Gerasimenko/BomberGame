using System;
using BomberGame.Models.Enum;

namespace BomberGame.Models.Entity;

public class Player
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;

    public int X { get; set; }
    public int Y { get; set; }

    public int BombsCount { get; set; } = 1;
    public int MaxBombs { get; set; } = 3;
    
    public int BombDamage { get; set; } = 1;

    public int ExplosionRadius { get; set; } = 2;

    public int Lives { get; set; } = 3;
    public bool IsAlive => Lives > 0;

    public CellType Type { get; set; }
    
    public DateTime LastMoveTime { get; set; } = DateTime.Now;
    public double MoveDelay { get; set; } = 300;
    
    public DateTime LastHitTime { get; set; } = DateTime.MinValue;
}