using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;
using Tronzelas.Client.ViewModel.INavigationService;

namespace Tronzelas.Client.ViewModel.LogarConta;

public class LogarContaViewModel(INavigationServices nav) : BindableObject
{
    private readonly INavigationServices nav = nav;
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private string email = string.Empty;
    private string senha = string.Empty;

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
        try{
            if (string.IsNullOrEmpty(Email))
            {
                await Shell.Current!.DisplayAlert("Erro", "O e-mail é um campo obrigatório", "Ok");
                return;
            }
            else if(string.IsNullOrEmpty(Senha))
            {
                await Shell.Current!.DisplayAlert("Erro", "A senha é um campo obrigatório", "Ok");
                return;
            }
            var usuario = new ClienteDTO
            {
                ClienteEmail = Email,
                ClienteSenha = Senha
            };

            var url = $"{UrlPath.BaseUrlPath}/logar/conta";
            var json = JsonSerializer.Serialize<ClienteDTO>(usuario, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                await Shell.Current!.DisplayAlert("Sucesso", "Logado com sucesso", "Ok");
                await SecureStorage.Default.SetAsync("emailUsuario", Email);
                nav.NavigateToAsync();
                
            }
            else
            {
            string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");

            }

        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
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
    

