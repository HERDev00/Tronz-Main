using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Tronzelas.Client.ViewModel.LogarConta
{
  
    public class LogarContaViewModel : BindableObject
    {
        private string email;
        private string senha;
       public string Email
    {
        get => email;
        set
        {
            email = value;
            OnPropertyChanged(nameof(Email));
        }
 
  
    }
    public string Senha
    {
        get => senha;
        set
        {
            senha = value;
            OnPropertyChanged(nameof(Senha));
        }
    }

    public ICommand GotoCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });

    public ICommand GotoLeiloesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LeiloesView");
    });
}
   
}