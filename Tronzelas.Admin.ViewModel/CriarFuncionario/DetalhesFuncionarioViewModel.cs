using System;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.CriarFuncionario;
[QueryProperty(nameof(FuncionarioIdJson), "funcionarioIdJson")]

public class DetalhesFuncionarioViewModel : BindableObject
{

    readonly HttpClient client = new ();
    readonly JsonSerializerOptions options = new () {PropertyNameCaseInsensitive = true};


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

    public ICommand GetFuncionarioCommand => new Command (async() =>
    {
        await Get();
    });

    

}
