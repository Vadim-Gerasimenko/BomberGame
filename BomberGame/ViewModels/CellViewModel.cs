using System;
using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class CellViewModel : ViewModelBase
{
    private CellType _type;
    private PowerUpType? _powerUpType;
    private Bitmap _iconBitmap;
    private static readonly Dictionary<string, Bitmap> _imageCache = new();
    
    public int X { get; init; }
    public int Y { get; init; }
    public int Size { get; init; } = 40;

    public CellType Type
    {
        get => _type;
        set
        {
            this.RaiseAndSetIfChanged(ref _type, value);
            this.RaisePropertyChanged(nameof(Color));
            UpdateIconBitmap();
            this.RaisePropertyChanged(nameof(HasIcon));
        }
    }

    public PowerUpType? PowerType
    {
        get => _powerUpType;
        set
        {
            this.RaiseAndSetIfChanged(ref _powerUpType, value);
            this.RaisePropertyChanged(nameof(DisplayText));
            UpdateIconBitmap();
            this.RaisePropertyChanged(nameof(HasIcon));
        }
    }
    
    public Bitmap IconBitmap
    {
        get => _iconBitmap;
        private set => this.RaiseAndSetIfChanged(ref _iconBitmap, value);
    }
    
    public bool HasIcon => IconBitmap != null;

    
    public string Color => GetColor();
    public string BorderColor => "#000000";

    private string GetColor()
    {
        return _type switch
        {
            CellType.Explosion => "#FF4500",
            CellType.Bomb => "#000000",
            CellType.BlinkingBomb => "#4F0505",
            CellType.Player1 => "#FF0000",
            CellType.Player2 => "#0000FF",
            CellType.Wall=> "#696969",
            CellType.DestructibleWall  => "#FFFFFF",
            CellType.PowerUp => GetPowerUpColor(),
            CellType.Empty => "#2E8B57",
            _ => "#FFFFFF"
        };
    }

    public string DisplayText
    {
        get
        {
            return _type switch
            {
                CellType.Explosion => "💥",
                CellType.Bomb or CellType.BlinkingBomb => "💣",
                CellType.Player1 => "P1",
                CellType.Player2 => "P2",
                CellType.PowerUp or CellType.Empty => GetPowerUpSymbol(),
                _ => ""
            };
        }
    }
    
    private string GetPowerUpSymbol()
    {
        if (!_powerUpType.HasValue) 
            return "";
        
        return _powerUpType.Value switch
        {
            PowerUpType.Speed => "⚡",
            PowerUpType.BombCount => "💣",
            PowerUpType.ExplosionRadius => "💥",
            PowerUpType.BombDamage => "⚔️",
            PowerUpType.Life => "❤️",
            _ => "?"
        };
    }

    private string GetPowerUpColor()
    {
        if (!PowerType.HasValue) return "#FFD700";

        return PowerType.Value switch
        {
            PowerUpType.Speed => "#00FF00",
            PowerUpType.BombCount => "#FFFF00",
            PowerUpType.ExplosionRadius => "#FFA500",
            PowerUpType.BombDamage => "#FF0000",
            PowerUpType.Life => "#FF69B4",
            _ => "#FFD700"
        };
    }
    
    public IBrush BackgroundBrush
    {
        get
        {
            return new ImageBrush(new Bitmap("avares://BomberGame/Assets/floor.png"))
            {
                Stretch = Stretch.Fill
            };
        }
    }
    
    private void UpdateIconBitmap()
    {
        string path = GetIconPath();
        
        if (string.IsNullOrEmpty(path) || path.Contains("floor.png"))
        {
            IconBitmap = null;
            return;
        }
        
        if (_imageCache.TryGetValue(path, out var cachedBitmap))
        {
            IconBitmap = cachedBitmap;
            return;
        }
        
        try
        {
            var uri = new Uri(path);
            using var stream = AssetLoader.Open(uri);
            var bitmap = new Bitmap(stream);
            
            _imageCache[path] = bitmap;
            IconBitmap = bitmap;
        }
        catch (Exception ex)
        {
            IconBitmap = null;
        }
    }
    
    private string GetIconPath()
    {
        if (Type == CellType.PowerUp && PowerType.HasValue)
        {
            return $"avares://BomberGame/Assets/powerup_{PowerType.Value.ToString().ToLower()}.png";
        }

        return Type switch
        {
            CellType.Player1 => "avares://BomberGame/Assets/player1.png",
            CellType.Player2 => "avares://BomberGame/Assets/player2.png",
            CellType.Bomb => "avares://BomberGame/Assets/bomb.png",
            CellType.BlinkingBomb => "avares://BomberGame/Assets/blinking_bomb.png",
            CellType.Explosion => "avares://BomberGame/Assets/explosion.png",
            CellType.Wall => "avares://BomberGame/Assets/wall.png",
            CellType.DestructibleWall => "avares://BomberGame/Assets/destructible_wall.png",
            _ => "avares://BomberGame/Assets/floor.png"
        };
    }
}