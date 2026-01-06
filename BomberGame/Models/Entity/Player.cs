using System;
using System.Collections.Generic;
using System.Linq;
using BomberGame.Models.Enum;

namespace BomberGame.Models.Entity;

public class Player
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; } = String.Empty;
    
    public int InitialLives { get; set; }
    public int InitialBombDamage { get; set; }
    public int InitialExplosionRadius { get; set; }
    public double InitialMoveDelay { get; set; }
    public int InitialMaxBombs { get; set; }
    public int? InitialMaxPowerUps { get; set; }

    public int X { get; set; }
    public int Y { get; set; }
    
    public int MaxBombs => GetEffectiveValue(p => p.Type == PowerUpType.BombCount, InitialMaxBombs);
    public int BombDamage => GetEffectiveValue(p => p.Type == PowerUpType.BombDamage, InitialBombDamage);
    public int ExplosionRadius => GetEffectiveValue(p => p.Type == PowerUpType.ExplosionRadius, InitialExplosionRadius);
    public double MoveDelay => GetEffectiveMoveDelay();
    public int Lives { get; set; }
    
    public List<PowerUp> ActivePowerUps { get; } = new();
    public bool CanAddPowerUp => InitialMaxPowerUps == null || ActivePowerUps.Count(p => !p.IsExpired && p.Type != PowerUpType.Life) < InitialMaxPowerUps;

    public bool IsAlive => Lives > 0;

    public CellType Type { get; set; }
    
    public DateTime LastMoveTime { get; set; } = DateTime.Now;
    public DateTime LastHitTime { get; set; } = DateTime.MinValue;
    
    private int GetEffectiveValue(Func<PowerUp, bool> filter, int baseValue)
    {
        int bonus = ActivePowerUps
            .Where(p => !p.IsExpired && filter(p))
            .Sum(p => 1);
        
        return baseValue + bonus;
    }
    
    private double GetEffectiveMoveDelay()
    {
        int speedBonus = ActivePowerUps.Count(p => !p.IsExpired && p.Type == PowerUpType.Speed);
        return InitialMoveDelay * Math.Pow(0.75, speedBonus);
    }
    
    public void AddPowerUp(PowerUp powerUp)
    {
        powerUp.CollectedAt = DateTime.Now;
        
        if (powerUp.Type == PowerUpType.Life && Lives < InitialLives)
            Lives++;
        else if (CanAddPowerUp)
            ActivePowerUps.Add(powerUp);
    }
    
    public void CleanupExpiredPowerUps()
    {
        ActivePowerUps.RemoveAll(p => p.IsExpired);
    }
    
    public string GetActivePowerUpsString()
    {
        var active = ActivePowerUps.Where(p => !p.IsExpired && p.Type != PowerUpType.Life).ToList();
        if (active.Count == 0) return "";
        
        return string.Join(" ", active.Select(p => p.IconSymbol));
    }
}