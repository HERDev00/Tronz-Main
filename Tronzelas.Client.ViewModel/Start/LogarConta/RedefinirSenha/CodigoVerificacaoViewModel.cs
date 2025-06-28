using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta.RedefinirSenha;

[QueryProperty(nameof(Busca), "Busca")]
public class CodigoVerificacaoViewModel() : BindableObject
{
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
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

    private string codigo = string.Empty;
    public string Codigo
    {
        get => codigo;
        set
        {
            codigo = value;
            OnPropertyChanged(nameof(Codigo));
        }
    }
    public ICommand VerificarCodigoCommand => new Command(async () =>
    {
        IsLoading = true;
        await VerificarCodigo();
        IsLoading = false;
    });
    public async Task VerificarCodigo()
    {
        string? userId = await SecureStorage.GetAsync("UserId");
        if (string.IsNullOrEmpty(Codigo))
        {
            await Shell.Current.DisplayAlert("Erro", "Por favor, insira o código de verificação.", "Ok");
            return;
        }
        // Implementar a lógica de verificação do código aqui
        var url = $"{UrlPath.BaseUrlPath}/verificar/codigo/{userId}/{Codigo}";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            await SecureStorage.SetAsync("userId", userId!.ToString());
            await Shell.Current.DisplayAlert("Sucesso", "Código de verificação válido!", "Ok");
            await Shell.Current.GoToAsync($"RedefinirSenhaView?Busca={Busca}");
        }
        else
        {
            string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
            await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
        }
    }
    public ICommand EnviarCodigoRedefinicaoCommand => new Command(async () =>
    {
        IsLoading = true;
        await EnviarCodigoRedefinicao();
        await Shell.Current.GoToAsync($"CodigoVerificacaoView?Busca={Busca}");
        IsLoading = false;
    });
    public async Task EnviarCodigoRedefinicao()
    {
        // Send via SMS (implement your SMS service)
        var url = $"{UrlPath.BaseUrlPath}/redefinir/senha/codigo/{Busca}";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            int id = await JsonSerializer.DeserializeAsync<int>(responseStream, options);
            if (id < 1)
            {
                await Shell.Current.DisplayAlert("Erro", "Usuário não encontrado.", "Ok");
                return;
            }
            await Shell.Current.DisplayAlert("Sucesso", "Código de redefinição foi reenviado com sucesso!", "Ok");
            await Shell.Current.GoToAsync($"CodigoVerificacaoView?Busca={Busca}");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Falha ao enviar o código de redefinição.", "Ok");
        }
    }

    public ICommand BackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
   
}
