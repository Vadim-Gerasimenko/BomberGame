using System.Reactive;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class RulesViewModel : ViewModelBase, IPageViewModel
{
    private readonly RootViewModel _root;

    public string RulesText =>
        @"Цель игры — уничтожить противника бомбами.

Управление:
Игрок 1: WASD + Space
Игрок 2: Стрелки + Enter

Бонусы:
⚡ Скорость
💣 Доп. бомба
💥 Радиус
⚔ Урон
❤️ Жизнь";

    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public RulesViewModel(RootViewModel root)
    {
        _root = root;
        BackCommand = ReactiveCommand.Create(() => _root.ShowMenu(), outputScheduler: RxApp.MainThreadScheduler);
    }
}