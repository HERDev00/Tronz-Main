using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;


namespace Tronzelas.Client.ViewModel.CriarConta;

[QueryProperty(nameof(UsuarioJson), "usuarioJson")]
public class IdentidadeViewModel : BindableObject
{
    private string _biFrontColor ="#FFFFFF"; 
    private string _biBackColor = "#FFFFFF";
    private string _rostoColor = "#FFFFFF";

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

    public string BiFrontColor
    {
        get => _biFrontColor;
        set
        {
            _biFrontColor = value;
            OnPropertyChanged(nameof(BiFrontColor));
        }
    }

    public string BiBackColor
    {
        get => _biBackColor;
        set
        {
            _biBackColor = value;
            OnPropertyChanged(nameof(BiBackColor));
        }
    }

    public string RostoColor
    {
        get => _rostoColor;
        set
        {
            _rostoColor = value;
            OnPropertyChanged(nameof(RostoColor));
        }
    }
    

    public ICommand AbrirCameraCommand => new Command<string> (async (string tipo) =>
    {
        var img = await MediaPicker.CapturePhotoAsync();
        if (img is not null)
        {
            var path = img.FullPath;
            switch (tipo)
            {
                case "Rosto":
                    Usuario.ClienteImgrosto = path;
                    if (RostoColor == "#FFFFFF")
                    {
                        RostoColor ="#FF0000";

                    }
                    break;
                case "BiFront":
                    Usuario.ClienteImgbifront = path;
                    if (BiFrontColor == "#FFFFFF")
                    {
                        BiFrontColor = "#FF0000";
                    }
                    break;
                case "BiBack":
                    Usuario.ClienteImgbiback = path;
                    if (BiBackColor == "#FFFFFF")
                    {
                        BiBackColor = "#FF0000";
                    }
                    break;
            }
        }

        
    });

    
    public ICommand GoToCriarContaView => new Command(async () =>
    {
        if (string.IsNullOrEmpty(Usuario.ClienteImgrosto) || string.IsNullOrEmpty(Usuario.ClienteImgbifront) 
        || string.IsNullOrEmpty(Usuario.ClienteImgbiback))
        {
            await Shell.Current.DisplayAlert("Erro", "É necessário enviar todas as imagens", "Ok");
            return;
        }

        var usuarioJson = JsonSerializer.Serialize(usuario);
        await Shell.Current.GoToAsync($"CriarContaView?usuarioJson={Uri.EscapeDataString(usuarioJson)}");
    });

    

}

