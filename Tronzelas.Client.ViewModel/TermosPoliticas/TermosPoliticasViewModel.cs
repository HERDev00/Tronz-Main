using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;

namespace Tronzelas.Client.ViewModel.TermosPoliticas;

[QueryProperty(nameof(UsuarioJson), "usuarioJson")]
public class TermosPoliticasViewModel : BindableObject
{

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

    private string check1 = "unchecked.png";
    public string Check1
    {
        get => check1;
        set
        {
            check1 = value;
            OnPropertyChanged(nameof(Check1));
        }
    }
    
    private string check2 = "unchecked.png";
    public string Check2
    {
        get => check2;
        set
        {
            check2 = value;
            OnPropertyChanged(nameof(Check2));
        }
    }
    

    public ICommand GoToPoliticasView => new Command(async () =>
    {
         var usuarioJson = JsonSerializer.Serialize(Usuario);
        await Shell.Current.GoToAsync($"PoliticasView?usuarioJson={Uri.EscapeDataString(usuarioJson)}");
    });

    public ICommand GotoCriarContaView => new Command(async () =>
    {
        var usuarioJson = JsonSerializer.Serialize(Usuario);
        await Shell.Current.GoToAsync($"//CriarContaView?usuarioJson={Uri.EscapeDataString(usuarioJson)}");
    });
}
