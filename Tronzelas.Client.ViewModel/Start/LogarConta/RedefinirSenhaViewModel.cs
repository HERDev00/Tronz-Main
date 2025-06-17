using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta;

public class RedefinirSenhaViewModel() : BindableObject
{
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    private int _attempts;
    private string email = string.Empty;
    private string senha = string.Empty;
    private string codigo = string.Empty;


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
    public string Codigo
    {
        get => codigo;
        set
        {
            codigo = value;
            OnPropertyChanged(nameof(Codigo));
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
    public ICommand SendResetCodeCommand => new Command(async () =>
    {
        IsLoading = true;
        await SendResetCodeAsync();
        IsLoading = false;
    });
    public async Task SendResetCodeAsync()
    {
        // Generate and store code
        string codigo = await SecureResetCodeManager
            .GenerateAndStoreResetCodeAsync();

        // Send via SMS (implement your SMS service)
        var url = $"{UrlPath.BaseUrlPath}/redefinir/senha/{email}/{codigo}";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                int id = await JsonSerializer.DeserializeAsync<int>(responseStream, options);
                if (id > 0)
                {
                    await SecureStorage.SetAsync("userId", id.ToString());
                }
                await Shell.Current.DisplayAlert("Sucesso", "Código de redefinição enviado com sucesso!", "Ok");
            }
        }
        else
            {
                await Shell.Current.DisplayAlert("Erro", "Falha ao enviar o código de redefinição.", "Ok");
            }

    }
    public ICommand VerifyResetCodeCommand => new Command (async () =>
    {
        if (string.IsNullOrEmpty(Codigo))
        {
            await Shell.Current.DisplayAlert("Erro", "Por favor, insira o código de redefinição.", "Ok");
            return;
        }
        IsLoading = true;
        bool isValid = await VerifyWithLimitAsync(await SecureStorage.GetAsync("userId"), Codigo);
        IsLoading = false;

        if (isValid)
        {
            await Shell.Current.GoToAsync($"RedefinirSenhaView?code={Codigo}");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Código inválido ou expirado. Tente novamente.", "Ok");
        }
    });
    public async Task<bool> VerifyWithLimitAsync(string userId, string code)
    {
        if (_attempts >= 5) return false;

        bool valid = await SecureResetCodeManager.VerifyResetCodeAsync(userId, code);
        if (!valid) _attempts++;

        return valid;
    }
    

}
