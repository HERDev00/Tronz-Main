using System;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Perfil;

public class EditarPerfilViewModel : BindableObject
{

    public ObservableCollection<Pais> Paises { get; } 
    = new ObservableCollection<Pais>(PaisService.Paises);
    readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    private ClienteDTO usuario = new();

    public ClienteDTO Usuario
    {
        get => usuario;
        set
        {
            usuario = value;
            OnPropertyChanged(nameof(Usuario));
        }
    }
    private Pais codigoSelecionado = new("Angola", "+244");
    public Pais CodigoSelecionado
    {
        get => codigoSelecionado;
        set
        {
            codigoSelecionado = value;
            OnPropertyChanged(nameof(CodigoSelecionado));
        }
    }
   
    private string imagem = "fotoadd.png";
    public string Imagem
    {
        get => imagem;
        set
        {
            imagem = value;
            OnPropertyChanged(nameof(Imagem));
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
    public ICommand SelecionarFotoCommand => new Command(async () =>
   {
       var img = await MediaPicker.PickPhotoAsync();
       if (img is not null)
       {
           Usuario.ClienteAvatar = img.FullPath;
           Imagem = img.FullPath;
           OnPropertyChanged(nameof(Imagem));
           OnPropertyChanged(nameof(Usuario));
       }
   });

    public ICommand GetUsuarioCommand => new Command(async () =>
    {
        await Get();
    });

    private async Task Get()
    {
        var idUsuario = await SecureStorage.Default.GetAsync("idUsuario");
        if (string.IsNullOrEmpty(idUsuario))
        {
            return;
        }
        int IdUsuario = int.Parse(idUsuario);
        var url = $"{UrlPath.BaseUrlPath}/buscar/cliente/{IdUsuario}";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                Usuario = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options) ?? new ();
            }
        }
    }
    public ICommand EditarCommand => new Command(async () =>
    {

        try
        {
            string? id = await SecureStorage.Default.GetAsync("idUsuario");
            using var formData = new MultipartFormDataContent
            {
                /* --------------------------------------------------------------------------------------------------- */
                // Adicionando dados pessoais do usuario
                { new StringContent(id), "Id" },
                { new StringContent(Usuario.ClienteNome), "Nome" },
                { new StringContent(Usuario.ClienteEmail), "Email" },
                { new StringContent(Usuario.ClienteTelefone), "Telefone" },
                { new StringContent(Usuario.ClientePais), "Pais" },
            };
            /* --------------------------------------------------------------------------------------------------- */
            // Adicionando as imagens ao formulário de maneira otimizada
            AdicionarArquivoAoFormData(formData, Usuario.ClienteAvatar, "Avatar");
            /* --------------------------------------------------------------------------------------------------- */
            // Enviando os dados para a API
            var response = await client.PutAsync($"{UrlPath.BaseUrlPath}/editar/perfil", formData);

            if (response.IsSuccessStatusCode)
            {
                IsLoading = false;
                await Shell.Current!.DisplayAlert("Sucesso", "Conta editada com sucesso", "Ok");
                await SecureStorage.Default.SetAsync("idUsuario", id);
                await SecureStorage.Default.SetAsync("emailUsuario", Usuario.ClienteEmail);
                await SecureStorage.Default.SetAsync("nomeUsuario", Usuario.ClienteNome);
                await SecureStorage.Default.SetAsync("avatarUsuario", Usuario.ClienteAvatar);
                await Shell.Current.GoToAsync("..");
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
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }

    });
    private void AdicionarArquivoAoFormData(MultipartFormDataContent formData, string caminho, string nomeCampo)
    {
        if (!string.IsNullOrEmpty(caminho) && File.Exists(caminho))
        {
            var mimeType = ObterTipoMime(caminho);
            var imagemStream = new StreamContent(File.OpenRead(caminho));
            imagemStream.Headers.ContentType = new MediaTypeHeaderValue(mimeType);
            formData.Add(imagemStream, nomeCampo, Path.GetFileName(caminho));
        }
    }
    private string ObterTipoMime(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".bmp" => "image/bmp",
            ".tiff" => "image/tiff",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream", // Padrão para tipos desconhecidos
        };
    }
     public ICommand MostrarSenhaCommand => new Command(() =>
    {
        SenhaVisibilidade = SenhaVisibilidade == "show.png" ? "hide.png" : "show.png";
        IsSenhaVisivel = SenhaVisibilidade == "show.png" ? "False" : "True";
        OnPropertyChanged(nameof(IsSenhaVisivel));
        OnPropertyChanged(nameof(SenhaVisibilidade));
    });
    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

}
