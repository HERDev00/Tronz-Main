using System;
using System.Windows.Input;
using Tronzelas.Client.ViewModel.INavigationService;

namespace Tronzelas.Client.ViewModel.StartingPage;

public class StartingPageViewModel : BindableObject
{
   
    public ICommand GotoCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });

    public ICommand GotoLogarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LogarContaView");
    });

}
