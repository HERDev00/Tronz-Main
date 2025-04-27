using Microsoft.Maui.Controls;
using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;

namespace Tronzelas.Client.ViewModel.Start.TermosPoliticas;

public class PoliticasViewModel : BindableObject
{


    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

    public ICommand GotoCriarContaView => new Command(async () =>
    {
       
        await Shell.Current.GoToAsync($"../..");
    });

}
