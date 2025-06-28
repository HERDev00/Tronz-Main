using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta.RedefinirSenha;
[QueryProperty(nameof(Busca), "Busca")]
public class RedefinirSenhaViewModel() : BindableObject
{
    HttpClient client = new();
    private string busca = string.Empty;
    public string Busca
    {
        get => busca;
        set
        {
            busca = value;
            OnPropertyChanged(nameof(Busca));
        }

    }
   private string senhaAlert = string.Empty;
    public string SenhaAlert
    {
        get => senhaAlert;
        set
        {
            senhaAlert = value;
            OnPropertyChanged(nameof(SenhaAlert));
        }
    } 
    private string senha = string.Empty;
    public string Senha
    {
        get => senha;
        set
        {
            senha = value;
            if (string.IsNullOrEmpty(senha))
            {
                SenhaAlert = String.Empty;
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (senha.Length < 6)
            {
                SenhaAlert = "A senha deve ter pelo menos 6 caracteres";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!senha.Any(char.IsUpper))
            {
                SenhaAlert = "A senha deve conter pelo menos uma letra maiúscula";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!senha.Any(char.IsDigit))
            {
                SenhaAlert = "A senha deve conter pelo menos um número";
                OnPropertyChanged(nameof(Senha));
                return;
            }
            if (!string.IsNullOrEmpty(senha))
            {
                SenhaAlert = string.Empty;
                OnPropertyChanged(nameof(Senha));
                return;
            }
            
            OnPropertyChanged(nameof(Senha));
        }
    }
    private string confirmarSenhaAlert = string.Empty;
    public string ConfirmarSenhaAlert
    {
        get => confirmarSenhaAlert;
        set
        {
            confirmarSenhaAlert = value;
            OnPropertyChanged(nameof(ConfirmarSenhaAlert));
        }
    } 
    private string confirmarSenha = string.Empty;
    public string ConfirmarSenha
    {
        get => confirmarSenha;
        set
        {
            confirmarSenha = value;
            if(!string.IsNullOrEmpty(confirmarSenha) && confirmarSenha != Senha)
            {
                ConfirmarSenhaAlert = "As senhas não coincidem";
            }
            else
            {
                ConfirmarSenhaAlert = string.Empty;
            }
            OnPropertyChanged(nameof(ConfirmarSenha));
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
    
    public ICommand RedefinirSenhaCommand => new Command(async () =>
    {
        IsLoading = true;
        if (SenhaAlert != string.Empty)
        {
            IsLoading = false;
            await Shell.Current.DisplayAlert("Erro", SenhaAlert, "OK");
            return;
        }
        if (ConfirmarSenhaAlert != string.Empty)
        {
            IsLoading = false;
            await Shell.Current.DisplayAlert("Erro", ConfirmarSenhaAlert, "OK");
            return;
        }
        var url = $"{UrlPath.BaseUrlPath}/redefinir/senha/{Busca}/{Senha}";
        var response = await client.PutAsync(url, null);
        if (response.IsSuccessStatusCode)
        {
            await Shell.Current!.DisplayAlert("Sucesso", "Senha redefinida com sucesso.", "OK");
            await Shell.Current!.GoToAsync("///StartingPageView/LogarContaView");
        }
        else
        {
            var errorMessage = await response.Content.ReadAsStringAsync();
            await Shell.Current!.DisplayAlert("Erro", $"Falha ao redefinir a senha: {errorMessage}", "OK");
        }
        
        IsLoading = false;
    });

}
