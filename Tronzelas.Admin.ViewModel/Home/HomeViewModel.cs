using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

public class HomeViewModel : BindableObject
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
      private ObservableCollection<LoteDTO> lotes { get; set; } = [];
    public ObservableCollection<LoteDTO> Lotes
    {
        get => lotes;
        set
        {
            lotes = value;
            OnPropertyChanged(nameof(Lotes));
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

    public ICommand ListarCatalogosCommand => new Command(async () =>
    {
        await Listar();
    });

     private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/catalogos";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                 var result = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(responseStream, options);
                Catalogos = new ObservableCollection<CatalogoDTO>(result!.Where(c => c.CatalogoId > 1).OrderBy(c => c.CatalogoId));
                }
        }
    }

     public ICommand PesquisarCatalogosCommand => new Command(async () =>
    {
        await Pesquisar();
        await PesquisarLotes();
        if(string.IsNullOrEmpty(Search))
        {
            await Listar();
        }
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
                Catalogos = new ObservableCollection<CatalogoDTO>(result!.Where(c => c.CatalogoTitulo.ToLower().Contains(Search.ToLower())));
            }
        }
    }
     private async Task PesquisarLotes()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
                Lotes = new ObservableCollection<LoteDTO>
                (result!.Where(l => l.LoteMarca.ToLower().Contains(Search.ToLower()) || 
                l.LoteModelo.ToLower().Contains(Search.ToLower()) ||
                l.LoteMatricula.ToLower().Contains(Search.ToLower()) ||
                l.LoteMarca.ToLower().Contains(Search.ToLower()) ));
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

     public ICommand GotoCriarCatalogo => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarCatalogoView");
    });

     public ICommand GotoMyLotesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("MyLotesView");
    });

    
}