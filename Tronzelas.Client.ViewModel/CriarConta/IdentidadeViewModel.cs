using System;
using System.Windows.Input;

namespace Tronzelas.Client.ViewModel.CriarConta;

public class IdentidadeViewModel
{
    public class MainPageViewModel : BindableObject
    {
        private string imgRosto = "";
        private string imgBiFront = "";
        private string imgBiBack = "";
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


        public ICommand AbrirCameraRostoCommand => new Command (async () =>
        {
            var img = await MediaPicker.CapturePhotoAsync();
            if (img is not null)
            {
                await img.OpenReadAsync();
                ImgRosto = img.FullPath;
                //Img.Add(new ImgModel {ImgsVeiculos = Img.FullPath});
            }
        });

        public ICommand AbrirCameraBiFrontCommand => new Command (async () =>
        {
            var img = await MediaPicker.CapturePhotoAsync();
            if (img is not null)
            {
                await img.OpenReadAsync();
                ImgBiFront = img.FullPath;
            }
        });

        public ICommand AbrirCameraBiBackCommand => new Command (async () =>
        {
            var img = await MediaPicker.CapturePhotoAsync();
            if (img is not null)
            {
                await img.OpenReadAsync();
                ImgBiBack = img.FullPath;
            }
        });

        public ICommand GoBack => new Command(async () =>
        {
            await Shell.Current.GoToAsync("..");
        });
    }
}
