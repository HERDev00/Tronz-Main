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
    public ICommand TerminarSessao => new Command(async () =>
    {
        SecureStorage.Default.RemoveAll();
        await Shell.Current.GoToAsync("///StartingPageView");
    });

}
