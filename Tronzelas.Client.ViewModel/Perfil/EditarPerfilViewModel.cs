using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using CountryData.Standard;
using MvvmHelpers;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Perfil;

public class EditarPerfilViewModel : BindableObject
{


    readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    private string clienteIdJson = string.Empty;

    private ClienteDTO cliente = new();

    public ClienteDTO Cliente
    {
        get => cliente;
        set
        {
            cliente = value;
            OnPropertyChanged(nameof(Cliente));
        }
    }

    private Country codigoSelecionado = new Country() { PhoneCode = "+244" };
    public Country CodigoSelecionado
    {
        get => codigoSelecionado;
        set
        {
            codigoSelecionado = value;
            OnPropertyChanged(nameof(CodigoSelecionado));
        }
    }

    public string ClienteIdJson
    {
        get => ClienteIdJson;
        set
        {
            clienteIdJson = value;
            if (!string.IsNullOrEmpty(ClienteIdJson))
            {
                Cliente.ClienteId = JsonSerializer.Deserialize<int>(clienteIdJson);
            }
        }
    }
   

    public ICommand SelecionarFotoCommand => new Command(async () =>
   {
       var img = await MediaPicker.PickPhotoAsync();
       if (img is not null)
       {
           Cliente.ClienteAvatar = img.FullPath;
           OnPropertyChanged(nameof(Cliente));
       }
   });

    public ICommand GobackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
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
        ClienteDTO usuario = new ClienteDTO() { ClienteId = IdUsuario };

        var url = $"{UrlPath.BaseUrlPath}/buscar/cliente/{IdUsuario}";

        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                var deserializedUsuario = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options);
                if (deserializedUsuario != null)
                {
                    Usuario = deserializedUsuario;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Erro", "Erro ao processar os dados do usuário", "Ok");
                }
            }
        }
    }



    private ClienteDTO usuario = new ClienteDTO();
    public ClienteDTO Usuario
    {
        get => usuario;
        set
        {
            usuario = value;
            OnPropertyChanged(nameof(Usuario));
        }
    }
    private string usuarioJson = string.Empty;
    public string UsuarioJson
    {
        get => UsuarioJson;
        set
        {
            usuarioJson = value;
            if (!string.IsNullOrEmpty(usuarioJson))
            {
                Usuario = JsonSerializer.Deserialize<ClienteDTO>(usuarioJson) ?? new ClienteDTO();

            }
        }
    }

    public ICommand EditarCommand => new Command(async () =>
    {

        try
        {
            if (string.IsNullOrEmpty(Usuario.ClienteEmail))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo e-mail", "Ok");
                return;
            }
            else if (string.IsNullOrEmpty(Usuario.ClienteSenha))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite sua nova senha", "Ok");
                return;
            }
            else if (string.IsNullOrEmpty(Usuario.ClientePais))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo país", "Ok");
                return;
            }
            else if (string.IsNullOrEmpty(Usuario.ClienteNome))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo nome", "Ok");
            }
            else if (string.IsNullOrEmpty(Usuario.ClienteTelefone))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o seu novo telefone", "Ok");
            }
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
