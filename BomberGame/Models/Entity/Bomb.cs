using System;

namespace BomberGame.Models.Entity;

public class Bomb
{
    public Guid OwnerId { get; set; }

    public int X { get; set; }
    public int Y { get; set; }
    
    public int Radius { get; set; } = 2;
    public int Timer { get; set; } = 3;
    
    public int Damage { get; set; } = 1;
    
    public DateTime PlantedAt { get; set; }
}