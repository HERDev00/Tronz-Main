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
    private bool isLoading = false;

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

        var usuario = new FuncionarioDTO
        {
            FuncionarioEmail = Email,
            FuncionarioSenha = Senha
        };

        var url = $"{UrlPath.BaseUrlPath}/logar/conta/funcionario/{usuario.FuncionarioEmail}/{usuario.FuncionarioSenha}";
        var response = await func.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            var jsonInfo = await response.Content.ReadAsStringAsync();
            var funcionario = JsonSerializer.Deserialize<FuncionarioDTO>(jsonInfo, options);

            if (funcionario is null)
            {
                IsLoading = false;
                await Shell.Current!.DisplayAlert("Erro", "Não encontramos nenhum usuário com estas credenciais", "Ok");
                return;
            }

            await SecureStorage.Default.SetAsync("idUsuario", funcionario.FuncionarioId.ToString());
            await SecureStorage.Default.SetAsync("emailUsuario", Email);
            await SecureStorage.Default.SetAsync("nomeUsuario", funcionario.FuncionarioNome);
            await SecureStorage.Default.SetAsync("avatarUsuario", funcionario.FuncionarioAvatar);
            await Shell.Current.GoToAsync("//HomeView");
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
