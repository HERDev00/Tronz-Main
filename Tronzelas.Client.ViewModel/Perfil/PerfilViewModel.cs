using System;
using System.Windows.Input;

namespace Tronzelas.Client.ViewModel.Perfil;

public class PerfilViewModel : BindableObject
{
    
    private string nome = string.Empty;
    public string Nome
    {
        get => nome;
        set
        {
            nome = value;
            if(!string.IsNullOrEmpty(nome))
            {
            OnPropertyChanged(nameof(Nome));
        }
    }
    }
    private string avatar = string.Empty;
    public string Avatar
    {
        get => avatar;
        set
        {
            avatar = value;
            if(!string.IsNullOrEmpty(avatar))
            {
            OnPropertyChanged(nameof(Avatar));
        }
    }
    }

     public ICommand GetUsuarioCommand => new Command(async () =>
    {
        await Get();
    });

    private async Task Get()
    {
        Nome = await SecureStorage.Default.GetAsync("nomeUsuario");
        Avatar = await SecureStorage.Default.GetAsync("avatarUsuario");
    }
    public ICommand TerminarSessao => new Command(async () =>
    {
        SecureStorage.Default.RemoveAll();
        await Shell.Current.GoToAsync("///StartingPageView");
    });

}
