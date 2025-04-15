using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.LgarFuncionario;

public class LogarContaViewModel() : BindableObject
{
    HttpClient funcionario = new HttpClient();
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
            var usuario = new FuncionarioDTO()
            {
                FuncionarioEmail = Email,
                FuncionarioSenha = Senha
            };

            var url = $"{UrlPath.BaseUrlPath}/logar/conta/funcionario";
            var url1 = $"{UrlPath.BaseUrlPath}/buscar/cliente";
            var json = JsonSerializer.Serialize<FuncionarioDTO>(usuario, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await funcionario.PostAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                var info = await funcionario.PostAsync(url1, content);
                var jsonInfo = await info.Content.ReadAsStringAsync();
                var cliente = JsonSerializer.Deserialize<ClienteDTO>(jsonInfo, options);

                await Shell.Current!.DisplayAlert("Sucesso", "Logado com sucesso", "Ok");
                await SecureStorage.Default.SetAsync("idUsuario", cliente.ClienteId.ToString());
                await SecureStorage.Default.SetAsync("emailUsuario", Email);
                await SecureStorage.Default.SetAsync("nomeUsuario", cliente.ClienteNome);
                await SecureStorage.Default.SetAsync("avatarUsuario", cliente.ClienteAvatar);

                await Shell.Current.GoToAsync("//HomeView");
                
            }
            else
            {
            string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");

            }

        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "OK");
        }
        
    });


    public ICommand GotoCriarContaView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarContaView");
    });

    public ICommand GotoLeiloesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("LeiloesView");
    });

}
    

