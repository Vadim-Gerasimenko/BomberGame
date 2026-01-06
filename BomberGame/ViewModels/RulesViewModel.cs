using System.Reactive;
using ReactiveUI;

namespace BomberGame.ViewModels;

public class RulesViewModel : ViewModelBase, IPageViewModel
{
    private readonly RootViewModel _root;

    public ReactiveCommand<Unit, Unit> BackCommand { get; }

    public RulesViewModel(RootViewModel root)
    {
        _root = root;
        BackCommand = ReactiveCommand.Create(() => _root.ShowMenu(), outputScheduler: RxApp.MainThreadScheduler);
    }
}