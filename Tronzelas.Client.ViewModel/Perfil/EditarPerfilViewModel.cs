using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Perfil;

public class EditarPerfilViewModel : BindableObject
{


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
            var usuario = new ClienteDTO
            {
                ClienteEmail = Usuario.ClienteEmail,
                ClienteSenha = Usuario.ClienteSenha,
                ClienteNome = Usuario.ClienteNome,
                ClientePais = Usuario.ClientePais,
                ClienteTelefone = Usuario.ClienteTelefone,
                ClienteAvatar = Usuario.ClienteAvatar,
                ClienteBI = Usuario.ClienteBI,
                ClienteId = Usuario.ClienteId

            };

            var url = $"{UrlPath.BaseUrlPath}/editar/perfil";
            var json = JsonSerializer.Serialize<ClienteDTO>(usuario, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            if (response.IsSuccessStatusCode)
            {

                await Shell.Current!.DisplayAlert("Sucesso", "Conta editada com sucesso", "Ok");
                await Shell.Current.GoToAsync("..");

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
    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

}
