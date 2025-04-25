using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Perfil;

public class PerfilViewModel : BindableObject
{

    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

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

     public ICommand GetUsuarioCommand => new Command(async () =>
    {
        await Get();
    });

    public ICommand GoToEditarPerfil => new Command<ClienteDTO>(async (ClienteDTO cliente) =>
    {
        await Shell.Current.GoToAsync($"EditarPerfilView");
    });


    private async Task Get()
    {
       var idUsuario = await SecureStorage.Default.GetAsync("idUsuario");
        int IdUsuario = int.Parse(idUsuario);
        ClienteDTO usuario = new ClienteDTO()  {ClienteId = IdUsuario};

        var json = JsonSerializer.Serialize<ClienteDTO>(usuario, options);
        var url = $"{UrlPath.BaseUrlPath}/buscar/cliente";
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(url, content);
        if (response.IsSuccessStatusCode)
        {
            using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                Usuario = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options);
            }
        }
    }
    public ICommand TerminarSessao => new Command(async () =>
    {
        SecureStorage.Default.RemoveAll();
        await Shell.Current.GoToAsync("///StartingPageView");
    });

}
