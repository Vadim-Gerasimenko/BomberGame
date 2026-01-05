using System;
using BomberGame.Models.Enum;

namespace BomberGame.Models.Entity;

public class Cell
{
    public int X { get; set; }
    public int Y { get; set; }
    public CellType Type { get; set; }
    public object? Tag { get; set; }
    public Guid? BombOwnerId { get; set; } 
}