using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;

public class HomeViewModel: BindableObject
{
    HttpClient client;
    JsonSerializerOptions options;

    public HomeViewModel()
    {
        client = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _= Listar();
    }

    private CatalogoDTO catalogo = new();
    public CatalogoDTO Catalogo
    {
        get => catalogo;
        set
        {
            catalogo = value;
            GotoCatalogoView.Execute(Catalogo.CatalogoId);
        }
    }

    private ObservableCollection<CatalogoDTO>? _catalogos = [];
    public ObservableCollection<CatalogoDTO>? Catalogos
    {
        get => _catalogos;
        set
        {
            _catalogos = value;
            OnPropertyChanged(nameof(Catalogos));
        }
    }
    private List<string> _catalogosFiltroCor = new List<string>
    {
        "#0000A4",
        "#FFFFFF",
        "#FFFFFF",
        "#FFFFFF"
    };
    public List<string> CatalogosFiltroCor
    {
        get => _catalogosFiltroCor;
        set
        {
            _catalogosFiltroCor = value;
            OnPropertyChanged(nameof(CatalogosFiltroCor));
        }
    }
    private string search = String.Empty;
    public string Search
    {
        get => search;
        set
        {
            search = value;
            OnPropertyChanged(nameof(Search));
        }
    }
    private bool isLoading { get; set; } = false;
    public bool IsLoading
    {
        get => isLoading;
        set
        {
            isLoading = value;
            OnPropertyChanged(nameof(IsLoading));
        }
    }

    public ICommand ListarCatalogosCommand => new Command(async () =>
    {
        await Listar();
    });

     private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/catalogos/mobile";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(responseStream, options) ?? [];
                Catalogos = new ObservableCollection<CatalogoDTO>(
                    result.OrderBy(c =>
                        c.CatalogoStatus == "a decorrer" ? 0 :
                        c.CatalogoStatus == "agendado" ? 1 :
                        c.CatalogoStatus == "encerrado" ? 2 : 3
                    ).ThenBy(c => c.CatalogoId)
                );
            }
        }
    }
    public ICommand FiltrarCatalogosCommand => new Command<string>(async (string status) =>
    {
        if (status == "todos")
        {
            await Listar();
            CatalogosFiltroCor = new List<string> { "#0000A4", "#FFFFFF", "#FFFFFF", "#FFFFFF" };
            return;
        }
        var url = $"{UrlPath.BaseUrlPath}/listar/catalogos/mobile";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(responseStream, options) ?? [];
                Catalogos = new ObservableCollection<CatalogoDTO>(result.Where(c => c.CatalogoStatus == status));
                CatalogosFiltroCor = new List<string>
                {
                    status == "todos" ? "#0000A4" : "#FFFFFF",
                    status == "a decorrer" ? "#0000A4" : "#FFFFFF",
                    status == "agendado" ? "#0000A4" : "#FFFFFF",
                    status == "encerrado" ? "#0000A4" : "#FFFFFF"
                };
            }
        }
    });

    
     public ICommand PesquisarCatalogosCommand => new Command(async () =>
   {
       IsLoading = true;
       await Pesquisar();
       if (string.IsNullOrEmpty(Search))
       {
           await Listar();
       }
       IsLoading = false;
   });

     private async Task Pesquisar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/catalogos";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(responseStream, options);
                Catalogos = new ObservableCollection<CatalogoDTO>
                (result!.Where(c => c.CatalogoTitulo.ToLower().Contains(Search.ToLower())));
            }
        }
    }

     public ICommand GotoCatalogoView => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var catalogoIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"///HomeView/CatalogoView?catalogoIdJson={Uri.EscapeDataString(catalogoIdJson)}");
        }
    });

     public ICommand GotoMyLotesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("MyLotesView");
    });

    
}