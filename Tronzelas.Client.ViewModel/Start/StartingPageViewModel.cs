using System;
using System.Windows.Input;


namespace Tronzelas.Client.ViewModel.Start;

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
