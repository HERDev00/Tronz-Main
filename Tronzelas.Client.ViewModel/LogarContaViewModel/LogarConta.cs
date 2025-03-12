using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.Main;

namespace Tronzelas.Client.ViewModel
{
    public class LogarContaViewModel : BindableObject
    {
        private string Email;
        private string senha;
       public string email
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
   
  /* public ICommand SignCommand => new Command (async () =>
   {
       if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Senha))
       {
           await App.Current.MainPage.DisplayAlert("Erro", "Preencha todos os campos", "OK");
           return;
       }
       await App.Current.MainPage.DisplayAlert("Sucesso", "Logado com sucesso", "OK");
   });
   
    }/*/
    }
}