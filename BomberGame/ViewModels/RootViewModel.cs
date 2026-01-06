using BomberGame.Models.Settings;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class RootViewModel : ViewModelBase
{
    private ViewModelBase _currentView;
    private GameSettings _gameSettings;
    public GameSettings GameSettings
    {
        get => _gameSettings;
        set => this.RaiseAndSetIfChanged(ref _gameSettings, value);
    }

    public ViewModelBase CurrentView
    {
        get => _currentView;
        set => this.RaiseAndSetIfChanged(ref _currentView, value);
    }

    public RootViewModel()
    {
        _gameSettings = new GameSettings();
        ShowMenu();
    }

    public void ShowMenu() =>
        CurrentView = new MainMenuViewModel(this);

    public void StartGame() =>
        CurrentView = new GameViewModel(this, GameSettings);

    public void ShowSettings() =>
        CurrentView = new SettingsViewModel(this, GameSettings);

    public void ShowRules() =>
        CurrentView = new RulesViewModel(this);
}