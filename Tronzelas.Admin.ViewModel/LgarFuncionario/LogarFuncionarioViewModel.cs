using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.LgarFuncionario;

public class LogarFuncionarioViewModel() : BindableObject
{

    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private string email = string.Empty;
    private string senha = string.Empty;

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

    public ICommand LogarCommand => new Command(async () =>
    {
        try{
            if (string.IsNullOrEmpty(Email))
            {
                await Shell.Current!.DisplayAlert("Erro", "O e-mail é um campo obrigatório", "Ok");
                return;
            }
            else if(string.IsNullOrEmpty(Senha))
            {
                await Shell.Current!.DisplayAlert("Erro", "A senha é um campo obrigatório", "Ok");
                return;
            }
            var usuario = new FuncionarioDTO
            {
                FuncionarioEmail = Email,
                FuncionarioSenha = Senha
            };

         
	 }
    public ICommand GotoCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });

    public ICommand GotoLeiloesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LeiloesView");
    });

}