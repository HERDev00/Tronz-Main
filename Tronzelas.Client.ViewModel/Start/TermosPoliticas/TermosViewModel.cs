using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;

namespace Tronzelas.Client.ViewModel.Start.TermosPoliticas;

public class TermosViewModel: BindableObject
{
    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

     public ICommand GoToPoliticasView => new Command(async () =>
    {
         
        await Shell.Current.GoToAsync($"PoliticasView");
    });

}
