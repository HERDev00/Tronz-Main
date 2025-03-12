using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.BaseURL;

<<<<<<< HEAD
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
=======
namespace Tronzelas.Client.ViewModel.LogarConta
{
   
    public class LogarContaViewModel() : BindableObject
    {
        HttpClient client = new HttpClient();
        JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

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

        public ICommand LogarCommand => new Command (async () =>
        {
            if(string.IsNullOrEmpty(Email)||string.IsNullOrEmpty(Senha))
            {
                await Shell.Current!.DisplayAlert("Erro", "Preencha todos campos", "Ok");
                return;
            }

            var cliente = new ClienteDTO()
>>>>>>> b07cd7e4321c803834f9c6ef58301cecf4aaeef6
            {
                ClienteEmail = Email,
                ClienteSenha = Senha
            };
<<<<<<< HEAD
            
        });
      
}
   
=======

            var url = $"{UrlPath.BaseUrlPath}/logar/conta";
            var json = JsonSerializer.Serialize<ClienteDTO>(cliente, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                await Shell.Current!.DisplayAlert("Sucesso", "Logado com sucesso", "Ok");
                await Shell.Current.GoToAsync("LeiloesView");
            }
            else
            {
                await Shell.Current!.DisplayAlert("Erro", "Email ou senha incorretos", "Ok");
            }

        });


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
>>>>>>> b07cd7e4321c803834f9c6ef58301cecf4aaeef6
