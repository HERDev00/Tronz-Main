using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using CountryData.Standard;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.CriarFuncionario;
[QueryProperty(nameof(FuncionarioJson), "funcionarioJson")]

public class CriarFuncionarioViewModel : BindableObject
{

    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private FuncionarioDTO funcionario = new FuncionarioDTO();
    public FuncionarioDTO Funcionario
    {
        get => funcionario;
        set
        {
            funcionario = value;
            OnPropertyChanged(nameof(Funcionario));
        }
    }
    private string funcionarioJson = string.Empty;
    public string FuncionarioJson
    {   
        get => funcionarioJson;
        set
        {
            funcionarioJson = value;
            if(!string.IsNullOrEmpty(funcionarioJson))
            {
            Funcionario = JsonSerializer.Deserialize<FuncionarioDTO>(funcionarioJson) ?? new FuncionarioDTO();

            }
        }
    }

    private string nome = string.Empty;
    public string Nome
    {
        get => nome;
        set
        {
            nome = value;
            OnPropertyChanged(nameof(Nome));
        }
    }

    private string email = string.Empty;
    public string Email
    {
        get => email;
        set
        {
            email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    private string telefone = string.Empty;
    public string Telefone 
    {
        get => telefone;
        set
        {
            telefone = value;
            OnPropertyChanged(nameof(Telefone));
        }
    }
  
  private string senha = string.Empty;
    public string Senha 
    {
        get => senha;
        set
        {
            senha = value;
            OnPropertyChanged(nameof(Senha));
        }
    }

   
    private string confirmarSenha = string.Empty;
    public string ConfirmarSenha
    {
        get => confirmarSenha;
        set
        {
            confirmarSenha = value;
            OnPropertyChanged(nameof(ConfirmarSenha));
        }
    }

    public ICommand SalvarDocumentosCommand => new Command(async () =>
    {
        try
        {
            
            if (Senha != ConfirmarSenha)
            {
                await Shell.Current.DisplayAlert("Erro", "As senhas não coincidem", "OK");
                return;
            }
            
            var funcionario = new FuncionarioDTO
            {
                FuncionarioEmail = Email,
                FuncionarioNome = Nome,
                FuncionarioSenha = Senha,
                FuncionarioTelefone = Telefone,
            };

            var url = $"{UrlPath.BaseUrlPath}/cadastrar/funcionario";
            var json = JsonSerializer.Serialize<FuncionarioDTO>(funcionario, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {

                await Shell.Current.DisplayAlert("Sucesso", "Funcionário cadastrado com sucesso!", "OK");
                await SecureStorage.Default.SetAsync("emailUsuario", Funcionario.FuncionarioEmail);
                await Shell.Current.GoToAsync("///FuncionariosView");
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

}
