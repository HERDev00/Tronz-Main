using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Tronzelas.Client.ViewModel.BaseURL;



namespace Tronzelas.Client.ViewModel.CriarConta;

public class CriarContaViewModel (): BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };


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
            await Shell.Current!.DisplayAlert("Erro", "Preencha todos campos", "Ok");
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

    private void Sign()
    {
        
    }

}
