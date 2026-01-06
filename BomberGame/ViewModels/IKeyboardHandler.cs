using Avalonia.Input;

namespace BomberGame.ViewModels;

public interface IKeyboardHandler
{
    void OnKeyDown(KeyEventArgs e);
}