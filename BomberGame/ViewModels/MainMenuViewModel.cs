using System;
using System.Reactive;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class MainMenuViewModel : ViewModelBase, IPageViewModel
{
    private readonly RootViewModel _root;

    public ReactiveCommand<Unit, Unit> PlayCommand { get; }
    public ReactiveCommand<Unit, Unit> SettingsCommand { get; }
    public ReactiveCommand<Unit, Unit> RulesCommand { get; }
    public ReactiveCommand<Unit, Unit> ExitCommand { get; }

    public MainMenuViewModel(RootViewModel root)
    {
        _root = root;
        PlayCommand = ReactiveCommand.Create(
            () => _root.StartGame(), outputScheduler: RxApp.MainThreadScheduler);
        SettingsCommand = ReactiveCommand.Create(() => _root.ShowSettings(), outputScheduler: RxApp.MainThreadScheduler);
        RulesCommand = ReactiveCommand.Create(() => _root.ShowRules(), outputScheduler: RxApp.MainThreadScheduler);
        ExitCommand = ReactiveCommand.Create(() => Environment.Exit(0), outputScheduler: RxApp.MainThreadScheduler);
    }
}