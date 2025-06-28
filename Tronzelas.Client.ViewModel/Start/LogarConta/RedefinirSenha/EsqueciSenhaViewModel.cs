using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Start.LogarConta.RedefinirSenha;

public class EsqueciSenhaViewModel() : BindableObject
{
    public ObservableCollection<Pais> Paises { get; } 
    = new ObservableCollection<Pais>(PaisService.Paises);
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    private string busca = string.Empty;
    private string senha = string.Empty;
    private string codigo = string.Empty;
    private string isTelefoneVisivel = "False";
    private string isEmailVisivel = "True";
    private Pais codigoSelecionado = new ("Angola", "+244");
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
    public string IsTelefoneVisivel
    {
        get => isTelefoneVisivel;
        set
        {
            isTelefoneVisivel = value;
            OnPropertyChanged(nameof(IsTelefoneVisivel));
        }

    }
    public string IsEmailVisivel
    {
        get => isEmailVisivel;
        set
        {
            isEmailVisivel = value;
            OnPropertyChanged(nameof(IsEmailVisivel));
        }

    }
    public Pais CodigoSelecionado
    {
        get => codigoSelecionado;
        set
        {
            codigoSelecionado = value;
            OnPropertyChanged(nameof(CodigoSelecionado));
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

    public ICommand EnviarCodigoRedefinicaoCommand => new Command(async () =>
    {
        IsLoading = true;
        await EnviarCodigoRedefinicao();
        IsLoading = false;
    });
    public async Task EnviarCodigoRedefinicao()
    {
        if (string.IsNullOrEmpty(Busca))
        {
            await Shell.Current.DisplayAlert("Erro", "Por favor, insira seu email ou número de telefone.", "Ok");
            return;
        }
        var url = $"{UrlPath.BaseUrlPath}/redefinir/senha/codigo/{Busca}";
        if (IsTelefoneVisivel == "True" && IsEmailVisivel == "False")
        {
            url = $"{UrlPath.BaseUrlPath}/redefinir/senha/codigo/{CodigoSelecionado.CodigoTelefonico + Busca}";
        }
        // Send via SMS (implement your SMS service)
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
            await Shell.Current.DisplayAlert("Sucesso", "Código de redefinição foi enviado ao seu número de telefone!", "Ok");
            await Shell.Current.GoToAsync($"CodigoVerificacaoView?Busca={Busca}");
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Falha ao enviar o código de redefinição.", "Ok");
        }
    }

    public ICommand MudarBuscaCommand => new Command<string>( (string tipoBusca) =>
    {
        if (tipoBusca == "Email")
        {
            IsEmailVisivel = "True";
            IsTelefoneVisivel = "False";
            Busca = string.Empty;
        }
        else if (tipoBusca == "telefone")
        {
            IsEmailVisivel = "False";
            IsTelefoneVisivel = "True";
            Busca = string.Empty;
        }
        
    });
}
