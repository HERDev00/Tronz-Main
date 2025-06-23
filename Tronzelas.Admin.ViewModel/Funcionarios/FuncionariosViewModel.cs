using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Funcionarios;

public class FuncionariosViewModel : BindableObject
{

    public FuncionariosViewModel()
    {
        client = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _ = Listar();
    }

    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    private ObservableCollection<FuncionarioDTO> funcionarios { get; set; } = [];
    public ObservableCollection<FuncionarioDTO> Funcionarios
    {
        get => funcionarios;
        set
        {
            funcionarios = value;
            OnPropertyChanged(nameof(Funcionarios));
        }
    }

    private FuncionarioDTO funcionario = new();

    public FuncionarioDTO Funcionario
    {
        get => funcionario;
        set
        {
            funcionario = value;
            GotoDetalhesCommand.Execute(Funcionario.FuncionarioId);
        }
    }

    private async Task ContarAdministradores()
{
    var url = $"{UrlPath.BaseUrlPath}/listar/funcionario";
    var response = await client.GetAsync(url);

    if (response.IsSuccessStatusCode)
    {
        using var responseStream = await response.Content.ReadAsStreamAsync();
        
        // Desserializa a lista de funcionários
        var funcionarios = await JsonSerializer.DeserializeAsync<ObservableCollection<FuncionarioDTO>>(responseStream, options) ?? [];

        // Conta quantos têm FuncionarioAdmin == true
        QuantidadeAdmins = funcionarios.Count(f => f.FuncionarioAdmin);
    }
}

         private int _quantidadeAdmins;
         public int QuantidadeAdmins
{
    get => _quantidadeAdmins;
    set
    {
        _quantidadeAdmins = value;
        OnPropertyChanged(nameof(QuantidadeAdmins)); 
    }
}



    public ICommand GotoCriarFuncionario => new Command(async () =>
     {
         await Shell.Current.GoToAsync("CriarFuncionarioView");
     });

    public ICommand GotoDetalhesCommand => new Command<int>(async (int id) =>
    {
        if (id > 0)
        {
            var FuncionarioIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"FuncionarioView?FuncionarioIdJson={Uri.EscapeDataString(FuncionarioIdJson)}");
        }
    });

    private string funcionariosSearch = String.Empty;
    public string FuncionariosSearch
    {
        get => funcionariosSearch;
        set
        {
            funcionariosSearch = value;
            OnPropertyChanged(nameof(FuncionariosSearch));
        }
    }
 




    public ICommand PesquisarCommand => new Command(async () =>
    {
        await Pesquisar();
        if (string.IsNullOrEmpty(FuncionariosSearch))
        {
            await Listar();
        }
    });

    public ICommand FuncionariosCommand => new Command(async () =>
    {
        await Listar();
    });



    private async Task Listar()
    {

        var url = $"{UrlPath.BaseUrlPath}/listar/funcionario";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Funcionarios = await JsonSerializer.DeserializeAsync<ObservableCollection<FuncionarioDTO>>(responseStream, options);
            }
        }
    }

    public async Task Pesquisar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/funcionario";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<FuncionarioDTO>>(responseStream, options);
                Funcionarios = new ObservableCollection<FuncionarioDTO>(result!.Where(f => f.FuncionarioNome.ToLower().Contains(FuncionariosSearch.ToLower())));
            }
        }
    }

    private async Task ContarAdminis()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/funcionario";
        var response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            var funcionarios = await JsonSerializer.DeserializeAsync<ObservableCollection<FuncionarioDTO>>(responseStream, options) ?? [];
            QuantidadeAdmins = funcionarios.Count(f => f.FuncionarioAdmin);
        }
    }
    
}
 
    

    