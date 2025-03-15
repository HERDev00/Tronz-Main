using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;


namespace Tronzelas.Client.ViewModel.CriarConta;


public class IdentidadeViewModel : BindableObject
{
    private string imgRosto = string.Empty;
    private string imgBiFront = string.Empty;
    private string imgBiBack = string.Empty;
    private string _biFrontColor ="#FFFFFF"; 
    private string _biBackColor = "#FFFFFF";
    private string _rostoColor = "#FFFFFF";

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
    
    public string ImgRosto 
    {
        get => imgRosto;
        set 
        {
            imgRosto = value;
            OnPropertyChanged(nameof(ImgRosto));
        }
    }

        public string ImgBiFront 
    {
        get => imgBiFront;
        set 
        {
            imgBiFront = value;
            OnPropertyChanged(nameof(ImgBiFront));
        }
    }
    
    public string ImgBiBack
    {
        get => imgBiBack;
        set 
        {
            imgBiBack = value;
            OnPropertyChanged(nameof(ImgBiBack));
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
                    ImgRosto = path;
                    if (RostoColor == "#FFFFFF")
                    {
                        RostoColor ="#FF0000";

                    }
                    break;
                case "BiFront":
                    ImgBiFront = path;
                    if (BiFrontColor == "#FFFFFF")
                    {
                        BiFrontColor = "#FF0000";
                    }
                    break;
                case "BiBack":
                    ImgBiBack = path;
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
        if (string.IsNullOrEmpty(ImgRosto) || string.IsNullOrEmpty(ImgBiFront) || string.IsNullOrEmpty(ImgBiBack))
        {
            await Shell.Current.DisplayAlert("Erro", "É necessário enviar todas as imagens", "Ok");
            return;
        }
        var usuario = new ClienteDTO
        {
            ClienteImgrosto = ImgRosto,
            ClienteImgbiback = ImgBiFront,
            ClienteImgbifront = ImgBiBack,
        };

        var usuarioJson = JsonSerializer.Serialize(usuario);
        await Shell.Current.GoToAsync($"CriarContaView?usuarioJson={Uri.EscapeDataString(usuarioJson)}");
    });

    

}

