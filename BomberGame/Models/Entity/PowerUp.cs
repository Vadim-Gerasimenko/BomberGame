using System;
using BomberGame.Models.Enum;

namespace BomberGame.Models.Entity;

public class PowerUp
{
    public int X { get; set; }
    public int Y { get; set; }
    public PowerUpType Type { get; set; }
    public bool IsActive { get; set; } = true;
    
    public DateTime CollectedAt { get; set; }
    public double DurationSeconds { get; set; } = 10.0;
    
    public bool IsExpired => Type != PowerUpType.Life && 
                             (DateTime.Now - CollectedAt).TotalSeconds > DurationSeconds;
    
    public string IconColor => GetColor();
    public string IconSymbol => GetSymbol();
    
    private string GetColor()
    {
        return Type switch
        {
            PowerUpType.Speed => "#00FF00",
            PowerUpType.BombCount => "#FFFF00",
            PowerUpType.ExplosionRadius => "#FFA500",
            PowerUpType.BombDamage => "#FF0000",
            PowerUpType.Life => "#FF69B4",
            _ => "#FFFFFF"
        };
    }
    
    private string GetSymbol()
    {
        return Type switch
        {
            PowerUpType.Speed => "⚡",
            PowerUpType.BombCount => "💣",
            PowerUpType.ExplosionRadius => "💥",
            PowerUpType.BombDamage => "⚔️",
            PowerUpType.Life => "❤️",
            _ => "?"
        };
    }
    
    public string DisplayName => Type switch
    {
        PowerUpType.Speed => "Ускорение",
        PowerUpType.BombCount => "Доп. бомба",
        PowerUpType.ExplosionRadius => "Радиус взрыва",
        PowerUpType.BombDamage => "Сила взрыва",
        PowerUpType.Life => "Доп. жизнь",
        _ => "Усиление"
    };
}