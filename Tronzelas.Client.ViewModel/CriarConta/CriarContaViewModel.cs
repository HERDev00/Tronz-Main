using System;
using System.Windows.Input;
using Tronzelas.Client.Main;
using Microsoft.Maui.Controls;
using Tronzelas.Client.DTO;


namespace Tronzelas.Client.ViewModel.CriarConta;

public class CriarContaViewModel : BindableObject
{

    private readonly Service.IMensagem App;
    public CriarContaViewModel(Service.IMensagem mensagem)
    {
        App = mensagem;
    }
    private string email;
    private string senha;
    private string telefone;
    private string nome;
    private string confsenha;
   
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

    public string ConfSenha
    {
        get => confsenha;
        set
        {
            confsenha = value;
            OnPropertyChanged(nameof(ConfSenha));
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

    public string Senha
    {
        get => senha;
        set
        {
            senha = value;
            OnPropertyChanged(nameof(Senha));
        }
    }

    public ICommand SignCommand => new Command (async () =>
    {
        if(string.IsNullOrEmpty(Email))
        {
            await App.ShortAlert("Erro", "O e-mail é obrigatório");
            return;
        }
        else if(string.IsNullOrEmpty(Senha))
        {
            await App.ShortAlert("Erro", "Crie uma senha");
            return;
        }
        else if(string.IsNullOrEmpty(Nome))
        {
            await App.ShortAlert("Erro", "O nome é obrigatório");
            return;
        }

        else if(string.IsNullOrEmpty(Telefone))
        {
            await App.ShortAlert("Erro", "O telefone é obrigatório");
            return;
        }
        else if(string.IsNullOrEmpty(ConfSenha))
        {
            await App.ShortAlert("Erro", "A confirmação da senha é obrigatória");
            return;
        }

        var user = new ClienteDTO
        {
            ClienteSenha = Senha,
            ClienteTelefone = Telefone
        };
       

    });

}
