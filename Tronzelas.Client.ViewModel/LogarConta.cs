using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Tronzelas.Client.ViewModel
{
    public class LogarConta : BindableObject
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
   
}