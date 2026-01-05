using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class CellViewModel : ViewModelBase
{
    private CellType _type;
    private PowerUpType? _powerUpType;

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
            this.RaisePropertyChanged(nameof(IconPath));
        }
    }

    public PowerUpType? PowerType
    {
        get => _powerUpType;
        set
        {
            this.RaiseAndSetIfChanged(ref _powerUpType, value);
            this.RaisePropertyChanged(nameof(DisplayText));
            this.RaisePropertyChanged(nameof(IconPath));
        }
    }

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

    public string IconPath
    {
        get
        {
            if (Type == CellType.PowerUp && PowerType.HasValue)
            {
                return $"Assets/powerup_{PowerType.Value.ToString().ToLower()}.png";
            }

            return Type switch
            {
                CellType.Player1 => "Assets/player1.png",
                CellType.Player2 => "Assets/player2.png",
                _ => ""
            };
        }
    }
}