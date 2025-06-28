using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;
namespace Tronzelas.Client.ViewModel.Start.LogarConta;

public class LogarContaViewModel() : BindableObject
{
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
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
    private string senhaVisibilidade = "hide.png";
    public string SenhaVisibilidade
    {
        get => senhaVisibilidade;
        set
        {
            senhaVisibilidade = value;
            OnPropertyChanged(nameof(SenhaVisibilidade));
        }
    }
    private string isSenhaVisivel = "True";
    public string IsSenhaVisivel
    {
        get => isSenhaVisivel;
        set
        {
            isSenhaVisivel = value;
            OnPropertyChanged(nameof(IsSenhaVisivel));
        }
    }
    
    private bool isLoading { get; set; } = false;
    public bool IsLoading
    {
        get => isLoading;
        set
        {
            isLoading = value;
            OnPropertyChanged(nameof(IsLoading));
        }
    }


    public ICommand LogarCommand => new Command(async () =>
    {
        IsLoading = true;
        try
        {
            if (string.IsNullOrEmpty(Email))
            {
                IsLoading = false;
                await Shell.Current!.DisplayAlert("Erro", "O e-mail é um campo obrigatório", "Ok");
                return;
            }
            else if (string.IsNullOrEmpty(Senha))
            {
                IsLoading = false;
                await Shell.Current!.DisplayAlert("Erro", "A senha é um campo obrigatório", "Ok");
                return;
            }
            var usuario = new ClienteDTO
            {
                ClienteEmail = Email,
                ClienteSenha = Senha
            };

            var url = $"{UrlPath.BaseUrlPath}/logar/conta/{usuario.ClienteEmail}/{usuario.ClienteSenha}";
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var jsonInfo = await response.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteDTO>(jsonInfo, options);
                if (cliente is null)
                {
                    IsLoading = false;
                    await Shell.Current!.DisplayAlert("Erro", "Não encontramos nenhum usuário com estas credenciais", "Ok");
                    return;
                }
                else if (cliente.ClienteEstadoconta == "banida")
                {
                    IsLoading = false;
                    await Shell.Current!.DisplayAlert("Erro", "Sua conta está bloqueada, entre em contato com o suporte", "Ok");
                    return;
                }
                else if (cliente.ClienteEstadoconta == "desativada")
                {
                    IsLoading = false;
                    await Shell.Current!.DisplayAlert("Erro", "Sua conta está desativada, entre em contato com o suporte", "Ok");
                    return;
                }
                await SecureStorage.Default.SetAsync("idUsuario", cliente.ClienteId.ToString());
                await SecureStorage.Default.SetAsync("emailUsuario", Email);
                await SecureStorage.Default.SetAsync("nomeUsuario", cliente.ClienteNome);
                await SecureStorage.Default.SetAsync("avatarUsuario", cliente.ClienteAvatar);
                await Shell.Current.GoToAsync("//HomeView");
                IsLoading = false;

            }
            else
            {
                IsLoading = false;
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }

        }
        catch (Exception ex)
        {
            IsLoading = false;
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }
    });
    public ICommand MostrarSenhaCommand => new Command(() =>
    {
        SenhaVisibilidade = SenhaVisibilidade == "show.png" ? "hide.png" : "show.png";
        IsSenhaVisivel = SenhaVisibilidade == "show.png" ? "False" : "True";
        OnPropertyChanged(nameof(IsSenhaVisivel));
        OnPropertyChanged(nameof(SenhaVisibilidade));
    });


    public ICommand GotoCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });

    public ICommand GotoLeiloesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LeiloesView");
    });
    public ICommand GotoEsqueciSenhaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("EsqueciSenhaView");
    });

}
    

