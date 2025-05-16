using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text.Json;
using System.Windows.Input;

using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.ListarCliente;

public class ListarClienteViewModel() : BindableObject
{
    
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    private ObservableCollection<ClienteDTO> clientes { get; set; } = [];
    public ObservableCollection<ClienteDTO> Clientes
    {
        get => clientes;
        set
        {
            clientes = value;
            OnPropertyChanged(nameof(Clientes));
        }
    }

    private ClienteDTO cliente = new();

    public ClienteDTO Cliente
    {
        get => cliente;
        set
        {
            cliente = value;
            GotoBanirClienteView.Execute(Cliente.ClienteId);
        }
    }

     private string clientesSearch = String.Empty;
    public string ClientesSearch
    {
        get => clientesSearch;
        set
        {
            clientesSearch = value;
            OnPropertyChanged(nameof(ClientesSearch));
        }
    }

    public ICommand PesquisarCommand => new Command (async () =>
    {
        await Pesquisar();
        if(string.IsNullOrEmpty(ClientesSearch))
        await Listar();
    });

    public ICommand ListarClienteCommand => new Command(async () =>
    {
        
        await Listar();

    });

    public ICommand GotoBanirClienteView => new Command<int> (async (int id) =>
    {
        if(id>0)
        {
            var ClienteIdJSon = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"BanirClienteView?ClienteIdJson={Uri.EscapeDataString(ClienteIdJSon)}");
        }
        
    });

    private async Task Listar()
    {
        
        var url = $"{UrlPath.BaseUrlPath}/listar/cliente";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Clientes = await JsonSerializer.DeserializeAsync<ObservableCollection<ClienteDTO>>(responseStream, options); 
            }
        }
    }

    public async Task Pesquisar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/cliente";
        var Response = await client.GetAsync(url);
        if(Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<ClienteDTO>>(responseStream, options);
                Clientes = new ObservableCollection<ClienteDTO>
                (result!.Where(c => c.ClienteNome.ToLower().Contains(ClientesSearch.ToLower())));
            }
        }  
    }

}
