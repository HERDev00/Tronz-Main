using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.CriarFuncionario;
[QueryProperty(nameof(FuncionarioIdJson), "FuncionarioIdJson")]

public class DetalhesFuncionarioViewModel : BindableObject
{

    readonly HttpClient client = new ();
    readonly JsonSerializerOptions options = new () {PropertyNameCaseInsensitive = true};

     private string funcionarioIdJson = string.Empty;
    public string FuncionarioIdJson
    {
        get => funcionarioIdJson;
        set
        {
            funcionarioIdJson = value;
            if(!string.IsNullOrEmpty(funcionarioIdJson))
            {
                Funcionario.FuncionarioId = JsonSerializer.Deserialize<int>(funcionarioIdJson);
            }
        }
    }

    private FuncionarioDTO funcionario = new();
    public FuncionarioDTO Funcionario
    {
        get => funcionario;
        set
        {
            funcionario = value;
            OnPropertyChanged(nameof(Funcionario));
        }
    }

    private async Task Get()
    {
        var url = $"{UrlPath.BaseUrlPath}/buscar/funcionario/{Funcionario.FuncionarioId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Funcionario = await JsonSerializer.DeserializeAsync<FuncionarioDTO>(responseStream, options);
            }
        }
    }

   

    public ICommand GetFuncionarioCommand => new Command (async() =>
    {
        await Get();
    });

    public ICommand EliminarFuncionarioComman => new Command(async () =>
    {
        try
        {
            if (Funcionario.FuncionarioId < 1)
            {
                await Shell.Current.DisplayAlert("Erro", "O funcionário que deseja eliminar não existe no sistema", "Ok");
                return;
            }

            
                var url = $"{UrlPath.BaseUrlPath}/eliminar/funcionario/{Funcionario.FuncionarioId}";
                var response = await client.DeleteAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Sucesso", "Funcionário eliminado com sucesso", "Ok");
                    await Shell.Current.GoToAsync("..");
                    return;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Erro", "Não conseguimos eliminar o funcionário", "Ok");
                    return;
                }

        }
        catch (Exception ex) when (ex is NullReferenceException || ex is ArgumentException)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro de dados: {ex.Message}", "Ok");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "Ok");
        }
    });

}
