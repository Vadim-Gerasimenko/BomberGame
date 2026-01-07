using System.Collections.Generic;
using Avalonia.Input;

namespace BomberGame.ViewModels;

public class InputManager
{
    private readonly HashSet<Key> _pressedKeys = new();
    
    public void KeyDown(Key key)
    {
        _pressedKeys.Add(key);
    }
    
    public void KeyUp(Key key)
    {
        _pressedKeys.Remove(key);
    }
    
    public bool IsKeyPressed(Key key) => _pressedKeys.Contains(key);
    
    public void Clear() => _pressedKeys.Clear();
}