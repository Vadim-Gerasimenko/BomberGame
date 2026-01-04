using BomberGame.Models.Enum;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class CellViewModel : ViewModelBase
{
    private CellType _type;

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
        }
    }

    public string Color => GetColor();
    public string BorderColor => "#000000";

    private string GetColor()
    {
        return Type switch
        {
            CellType.Empty => "#2E8B57",
            CellType.Wall => "#696969",
            CellType.Bomb => "#000000",
            CellType.BlinkingBomb => "#4F0505",
            CellType.Explosion => "#FF4500",
            CellType.Player1 => "#FF0000",
            CellType.Player2 => "#0000FF",
            _ => "#FFFFFF"
        };
    }
}