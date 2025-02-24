using System;
using System.Windows.Input;
using Tronzelas.Client.Main;
using Tronzelas.Client.View;
using Microsoft.Maui.Controls.Compatibility;



namespace Tronzelas.Client.ViewModel.CriarcontaViewModel;

public class CriarcontaViewModel : BindableObject
{

    private string email;
    private string codigo;
    private string telefone;
    private string nome;
    private string avatar;
    private string nif;
    private string pais;
    private string cidade;
    private string morada;

    public string Telefone
    {
        get => telefone;
        set
        {
            telefone = value;
            OnPropertyChanged(nameof(Telefone));
        }
    }

    public string Nome
    {
        get => nome;
        set
        {
            nome = value;
            OnPropertyChanged(nameof(Nome));
        }
    }

    public string Avatar
    {
        get => avatar;
        set
        {
            avatar = value;
            OnPropertyChanged(nameof(Avatar));
        }
    }

    public string Nif
    {
        get => nif;
        set
        {
            nif = value;
            OnPropertyChanged(nameof(Nif));
        }
    }

    public string Pais
    {
        get => pais;
        set
        {
            pais = value;
            OnPropertyChanged(nameof(Pais));
        }
    }

    public string Cidade
    {
        get => cidade;
        set
        {
            cidade = value;
            OnPropertyChanged(nameof(Cidade));
        }
    }

    public string Morada
    {
        get => morada;
        set
        {
            morada = value;
            OnPropertyChanged(nameof(Morada));
        }
    }


    public string Email
    {

        get => email;
        set
        {
            email = value;
            OnPropertyChanged(nameof(Email));
        }

    }

    public string Codigo
    {
        get => codigo;
        set
        {
            codigo = value;
            OnPropertyChanged(nameof(Codigo));
        }
    }

    public ICommand SignCommand => new Command (async () =>
    {
        if(string.IsNullOrEmpty(Email)||string.IsNullOrEmpty(Codigo)||string.IsNullOrEmpty(Nome)||
           string.IsNullOrEmpty(Nif)||string.IsNullOrEmpty(Telefone)||string.IsNullOrEmpty(Pais)||
           string.IsNullOrEmpty(Morada)||string.IsNullOrEmpty(Cidade) )
        {
            await App.Current!.MainPage!.DisplayAlert("Erro", "Preencha todos campos", "Ok");
            return;
        }

        var ususario = await App.Current.DataBase.GetUsuarioAsync(Email, Codigo);

        if( usuario != null)
        {
            await App.Current!.MainPage!.DisplayAlert("Erro", "Este usuário já existe!", "Ok");
            return;
        }

        App.Current.MainPage = new DashboardPage();

    });

    

    private void Sign()
    {
        
    }

}
