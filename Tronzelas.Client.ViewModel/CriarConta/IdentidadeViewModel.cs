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
    private Color _biFrontColor = Color.FromArgb("#FFFFFF"); 
    private Color _biBackColor = Color.FromArgb("#FFFFFF");
    private Color _rostoColor = Color.FromArgb("#FFFFFF");

    public Color BiFrontColor
    {
        get => _biFrontColor;
        set
        {
            _biFrontColor = value;
            OnPropertyChanged(nameof(BiFrontColor));
        }
    }

    public Color BiBackColor
    {
        get => _biBackColor;
        set
        {
            _biBackColor = value;
            OnPropertyChanged(nameof(BiBackColor));
        }
    }

    public Color RostoColor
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
                    if (RostoColor == Color.FromArgb("#FFFFFF"))
                    {
                        RostoColor = Color.FromArgb("#FF0000");
                    }
                    break;
                case "BiFront":
                    ImgBiFront = path;
                    if (BiFrontColor == Color.FromArgb("#FFFFFF"))
                    {
                        BiFrontColor = Color.FromArgb("#FF0000");
                    }
                    break;
                case "BiBack":
                    ImgBiBack = path;
                    if (BiBackColor == Color.FromArgb("#FFFFFF"))
                    {
                        BiBackColor = Color.FromArgb("#FF0000");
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

