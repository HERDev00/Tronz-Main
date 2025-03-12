using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Tronzelas.Client.ViewModel.CriarConta;


public class IdentidadeViewModel : BindableObject
{
    private string imgRosto = "";
    private string imgBiFront = "";
    private string imgBiBack = "";
    private Color _biFrontColor = Color.FromArgb("#FFFFFF"); 
    private Color _biBackColor = Color.FromArgb("#FFFFFF");
    private Color _rostoColor = Color.FromArgb("#FFFFFF");

    public Color BiFrontColor
    {
        get => _biFrontColor;
        set
        {
            _biFrontColor = value;
            OnPropertyChanged();
        }
    }

    public Color BiBackColor
    {
        get => _biBackColor;
        set
        {
            _biBackColor = value;
            OnPropertyChanged();
        }
    }

    public Color RostoColor
    {
        get => _rostoColor;
        set
        {
            _rostoColor = value;
            OnPropertyChanged();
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

    public new event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ICommand GoToCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });
}

