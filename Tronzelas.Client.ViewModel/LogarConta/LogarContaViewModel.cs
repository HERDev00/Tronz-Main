using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace Tronzelas.Client.ViewModel.LogarConta;

    public class LogarContaViewModel : BindableObject
    {

        private readonly Service.IMensagem App;
        public LogarContaViewModel(Service.IMensagem mensagem)
        {
            App = mensagem;
        }
    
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

        public ICommand LogarCommand => new Command(async () =>
        {
            if (string.IsNullOrEmpty(Email))
            {
                await App.ShortAlert("Erro", "O e-mail é um campo obrigatório");
                return;
            }
            else if(string.IsNullOrEmpty(Senha))
            {
                await App.ShortAlert("Erro", "A senha é um campo obrigatório");
                return;
            }
            var usuario = new DTO.ClienteDTO
            {
                ClienteEmail = Email,
                ClienteSenha = Senha
            };
            
        });
      
}
   
