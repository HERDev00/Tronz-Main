using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.BaseURL;



namespace Tronzelas.Client.ViewModel.CriarConta;

public class CriarContaViewModel (): BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };


    private string email;
    private string senha;
    private string confirmarsenha;
    private string telefone;
    private string nome;
    private string avatar;
    private string bi;
    private string imgBiFront;
    private string imgBiBack;
    private string imgRosto;
    private string check1 = "unchecked.png";
    private string check2 = "unchecked.png";

    public string Nome
    {
        get => nome;
        set
        {
            nome = value;
            OnPropertyChanged(nameof(Nome));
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
    public string Telefone
    {
        get => telefone;
        set
        {
            telefone = value;
            OnPropertyChanged(nameof(Telefone));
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

    public string BI
    {
        get => bi;
        set
        {
            bi = value;
            OnPropertyChanged(nameof(BI));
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
    

    public string ImgRosto
    {
        get => imgRosto;
        set
        {
            imgRosto = value;
            OnPropertyChanged(nameof(ImgRosto));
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

     public string ConfirmarSenha
    {
        get => confirmarsenha;
        set
        {
            confirmarsenha = value;
            OnPropertyChanged(nameof(ConfirmarSenha));
        }
    }

    public string Check1
    {
        get => check1;
        set
        {
            check1 = value;
            OnPropertyChanged(nameof(Check1));
        }
    }
     public string Check2
    {
        get => check2;
        set
        {
            check2 = value;
            OnPropertyChanged(nameof(Check2));
        }
    }

    public ICommand SignCommand => new Command (async () =>
    {
        if(string.IsNullOrEmpty(Email)||string.IsNullOrEmpty(Senha)||string.IsNullOrEmpty(Nome)||
           string.IsNullOrEmpty(imgBiFront)||string.IsNullOrEmpty(imgBiBack)||string.IsNullOrEmpty(imgRosto)||
           string.IsNullOrEmpty(BI)||string.IsNullOrEmpty(Telefone)||string.IsNullOrEmpty(ConfirmarSenha))
        {
            await Shell.Current!.DisplayAlert("Erro", "Preencha todos campos", "Ok");
            return;
        }
        if(Senha != ConfirmarSenha )
        {
            await Shell.Current!.DisplayAlert("Erro", "As senhas não coincidem", "Ok");
            return;
        }
        var usuario = await client.PostAsync($"{UrlPath.BaseUrlPath}/criar/conta",
         new StringContent(JsonSerializer.Serialize(this), Encoding.UTF8, "application/json"));

        if( usuario != null)
        {
            await Shell.Current!.DisplayAlert("Erro", "Este usuário já existe!", "Ok");
            return;
        }

         await Shell.Current.GoToAsync("//LeiloesView");

    });

    public ICommand Check1Command => new Command(async () =>
    {
        if (Check1 == "unchecked.png")
        {
            Check1 = "checked.png";
        }
        else
        {
            Check1 = "unchecked.png";
        }
    });
      public ICommand Check2Command => new Command(async () =>
    {
        if (Check2 == "unchecked.png")
        {
            Check2 = "checked.png";
        }
        else
        {
            Check2 = "unchecked.png";
        }
    });

    public ICommand GoToLogarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("///LogarContaView");
    });

    public ICommand GotoIdentidadeView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("IdentidadeView");
    });

}
