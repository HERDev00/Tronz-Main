using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.LgarFuncionario;

public class LogarContaViewModel : BindableObject
{
    HttpClient func = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private string email = string.Empty;
    private string senha = string.Empty;

    private string showPassword = "cego";
    public string ShowPassword
    {
        get => showPassword;
        set
        {
            showPassword = value;
            OnPropertyChanged(nameof(ShowPassword));
        }
    }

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
        try
        {
            if (string.IsNullOrEmpty(Email))
            {
                await Shell.Current!.DisplayAlert("Erro", "O e-mail é um campo obrigatório", "Ok");
                return;
            }
            else if (string.IsNullOrEmpty(Senha))
            {
                await Shell.Current!.DisplayAlert("Erro", "A senha é um campo obrigatório", "Ok");
                return;
            }
            var funcionario = new FuncionarioDTO()
            {
                FuncionarioEmail = Email,
                FuncionarioSenha = Senha
            };

            var url = $"{UrlPath.BaseUrlPath}/logar/conta/funcionario/{funcionario.FuncionarioEmail}/{funcionario.FuncionarioSenha}";
            var response = await func.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var jsonInfo = await response.Content.ReadAsStringAsync();
                var trabalhador = JsonSerializer.Deserialize<FuncionarioDTO>(jsonInfo, options);
                await Shell.Current!.DisplayAlert("Sucesso", "Logado com sucesso", "Ok");

                await SecureStorage.Default.SetAsync("idFuncionario", trabalhador.FuncionarioId.ToString());
                await SecureStorage.Default.SetAsync("emailFuncionario", Email);
                await SecureStorage.Default.SetAsync("nomeFuncionario", trabalhador.FuncionarioNome);
                await SecureStorage.Default.SetAsync("avatarFuncionario", trabalhador.FuncionarioAvatar);
                await SecureStorage.Default.SetAsync("adminFuncionario", trabalhador.FuncionarioAdmin.ToString());

                await Shell.Current.GoToAsync("///HomeView");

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
    
        public ICommand MostrarSenhaCommand => new Command(() =>
    {
        SenhaVisibilidade = SenhaVisibilidade == "show.png" ? "hide.png" : "show.png";
        IsSenhaVisivel = SenhaVisibilidade == "show.png" ? "False" : "True";
        OnPropertyChanged(nameof(IsSenhaVisivel));
        OnPropertyChanged(nameof(SenhaVisibilidade));
    });

  
}
