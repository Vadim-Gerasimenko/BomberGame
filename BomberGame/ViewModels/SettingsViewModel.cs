using System.Reactive;
using BomberGame.Models.Settings;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class SettingsViewModel : ViewModelBase, IPageViewModel
{
    private readonly RootViewModel _root;
    private GameSettings _currentSettings;

    public GameSettings CurrentSettings
    {
        get => _currentSettings;
        set => this.RaiseAndSetIfChanged(ref _currentSettings, value);
    }

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> ResetCommand { get; }
    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public int[] GridSizeOptions { get; } = { 9, 11, 13, 15, 17, 19, 21, 23, 25 };
    public int[] CellSizeOptions { get; } = { 20, 25, 30, 35, 40, 45, 50, 60, 70, 80 };
    public int[] LivesOptions { get; } = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    public int[] DamageOptions { get; } = { 1, 2, 3, 4, 5 };
    public int[] RadiusOptions { get; } = { 1, 2, 3, 4, 5 };
    public int[] BombCountOptions { get; } = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
    public double[] SpeedOptions { get; } = { 1000, 500, 300, 200, 150, 100, 50 };

    public SettingsViewModel(RootViewModel root, GameSettings settings)
    {
        _root = root;
        CurrentSettings = settings.Clone();

        SaveCommand = ReactiveCommand.Create(SaveSettings);
        ResetCommand = ReactiveCommand.Create(ResetSettings);
        BackCommand = ReactiveCommand.Create(ShowMenu);
    }

    private void SaveSettings()
    {
        _root.GameSettings = CurrentSettings.Clone();
        ShowMenu();
    }

    private void ResetSettings()
    {
        CurrentSettings.ResetToDefaults();
    }

    private void ShowMenu()
    {
        _root.ShowMenu();
    }
}