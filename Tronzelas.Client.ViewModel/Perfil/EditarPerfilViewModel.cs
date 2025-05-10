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


    readonly HttpClient client = new ();
    readonly JsonSerializerOptions options = new () {PropertyNameCaseInsensitive = true};
    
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

    private Country codigoSelecionado = new Country(){PhoneCode = "+244"};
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
            if(!string.IsNullOrEmpty(ClienteIdJson))
            {
                Cliente.ClienteId = JsonSerializer.Deserialize<int>(clienteIdJson);
            }
        }
    }

    public ICommand GobackCommand => new Command (async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

    public ICommand GetUsuarioCommand => new Command(async() => 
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
        ClienteDTO usuario = new ClienteDTO()  {ClienteId = IdUsuario};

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
            if(!string.IsNullOrEmpty(usuarioJson))
            {
            Usuario = JsonSerializer.Deserialize<ClienteDTO>(usuarioJson) ?? new ClienteDTO();

            }
        }
    }

   public ICommand EditarCommand => new Command(async () =>
   {

          try{
            if (string.IsNullOrEmpty(Usuario.ClienteEmail))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo e-mail", "Ok");
                return;
            }
            else if(string.IsNullOrEmpty(Usuario.ClienteSenha))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite sua nova senha", "Ok");
                return;
            }
            else if(string.IsNullOrEmpty(Usuario.ClientePais))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo país", "Ok");
                return;
            }
            else if(string.IsNullOrEmpty(Usuario.ClienteNome))
            {
                await Shell.Current!.DisplayAlert("Erro", "Digite o novo nome", "Ok");
            }
            else if(string.IsNullOrEmpty(Usuario.ClienteTelefone))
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
            var url1 = $"{UrlPath.BaseUrlPath}/buscar/cliente";
            var json = JsonSerializer.Serialize<ClienteDTO>(usuario, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                var info = await client.PutAsync(url1, content);
                var jsonInfo = await info.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteDTO>(jsonInfo, options);

                await Shell.Current!.DisplayAlert("Sucesso", "Editado com sucesso", "Ok");
                //await SecureStorage.Default.SetAsync("idUsuario", cliente.ClienteId.ToString());
                //await SecureStorage.Default.SetAsync("emailUsuario", Email);
                //await SecureStorage.Default.SetAsync("nomeUsuario", cliente.ClienteNome);
                //await SecureStorage.Default.SetAsync("avatarUsuario", cliente.ClienteAvatar); 

                await Shell.Current.GoToAsync("//HomeView");
                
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

   /*  SUGESTÃO DO DS public ICommand EditarPerfilCommand => new Command(async () =>
{
    try
    {
        // Validações dos campos obrigatórios
        if (string.IsNullOrEmpty(Usuario.ClienteEmail) || string.IsNullOrEmpty(Usuario.ClienteNome) || string.IsNullOrEmpty(Usuario.ClienteSenha) || string.IsNullOrEmpty(Usuario.ClienteTelefone))
        {
            await Shell.Current.DisplayAlert("Erro", "Preencha todos os campos obrigatórios", "Ok");
            return;
        }

        // Obter o ID e avatar atual do SecureStorage
        var userId = await SecureStorage.Default.GetAsync("idUsuario");
        var avatarAtual = await SecureStorage.Default.GetAsync("avatarUsuario");

        if (string.IsNullOrEmpty(userId))
        {
            await Shell.Current.DisplayAlert("Erro", "Usuário não identificado", "Ok");
            return;
        }

        var usuario = new ClienteDTO
        {
            ClienteId = int.Parse(userId),
            ClienteNome = Usuario.ClienteNome,
            ClienteEmail = Usuario.ClienteEmail,
            ClienteSenha = Usuario.ClienteSenha,
            ClientePais = Usuario.ClientePais,
            ClienteTelefone = Usuario.ClienteTelefone,
            ClienteAvatar = Usuario.ClienteAvatar // Mantém o avatar existente
        };

        var url = $"{UrlPath.BaseUrlPath}/editar/cliente";
        var json = JsonSerializer.Serialize(usuario, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync(url, content);

        if (response.IsSuccessStatusCode)
        {
            // Atualiza os dados no SecureStorage
            await SecureStorage.Default.SetAsync("emailUsuario", Usuario.ClienteEmail);
            await SecureStorage.Default.SetAsync("nomeUsuario", Usuario.ClienteNome);
            
            await Shell.Current.DisplayAlert("Sucesso", "Perfil atualizado!", "Ok");
        }
        else
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            await Shell.Current.DisplayAlert("Erro", $"Falha na atualização: {errorContent}", "OK");
        }
    }
    catch (Exception ex)
    {
        await Shell.Current.DisplayAlert("Erro", $"Exceção: {ex.Message}", "OK");
    }
});*/


}
