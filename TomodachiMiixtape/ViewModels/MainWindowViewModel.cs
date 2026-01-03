using Avalonia.Controls;
using TomodachiMiixtape.ViewModels.Screens;
using TomodachiMiixtape.Views;

namespace TomodachiMiixtape.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ViewModelBase CurrentScreen
    {
        get => field;
        set => SetProperty(ref field, value);
    } = new WelcomeScreenViewModel();
}