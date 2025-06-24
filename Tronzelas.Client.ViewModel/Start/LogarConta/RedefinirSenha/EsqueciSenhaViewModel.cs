using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta.RedefinirSenha;

public class EsqueciSenhaViewModel() : BindableObject
{
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    private string busca = string.Empty;
    private string senha = string.Empty;
    private string codigo = string.Empty;

    public string Busca
    {
        get => busca;
        set
        {
            busca = value;
            OnPropertyChanged(nameof(Busca));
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
        if (string.IsNullOrEmpty(Busca))
        {
            await Shell.Current.DisplayAlert("Erro", "Por favor, insira seu email ou número de telefone.", "Ok");
            return;
        }
        if (string.IsNullOrEmpty(codigo))
        {
            await Shell.Current.DisplayAlert("Erro", "Erro ao gerar o código de redefinição.", "Ok");
            return;
        }

        // Send via SMS (implement your SMS service)
        var url = $"{UrlPath.BaseUrlPath}/redefinir/senha/codigo/{Busca}/{codigo}";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            int id = await JsonSerializer.DeserializeAsync<int>(responseStream, options);
            if (id > 0)
            {
                await SecureStorage.SetAsync("userId", id.ToString());
            }
            await Shell.Current.DisplayAlert("Sucesso", "Código de redefinição foi enviado ao seu número de telefone!", "Ok");
            await Shell.Current.GoToAsync($"CodigoVerificacaoView?Busca={Busca}");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Falha ao enviar o código de redefinição.", "Ok");
        }
    }
    
}
