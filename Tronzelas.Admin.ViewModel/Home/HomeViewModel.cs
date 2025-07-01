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
    private ObservableCollection<CatalogoDTO>? _catalogosAtivos = [];
    public ObservableCollection<CatalogoDTO>? CatalogosAtivos
    {
        get => _catalogosAtivos;
        set
        {
            _catalogosAtivos = value;
            OnPropertyChanged(nameof(CatalogosAtivos));
        }
    }
    private ObservableCollection<CatalogoDTO>? _catalogosAgendados = [];
    public ObservableCollection<CatalogoDTO>? CatalogosAgendados
    {
        get => _catalogosAgendados;
        set
        {
            _catalogosAgendados = value;
            OnPropertyChanged(nameof(CatalogosAgendados));
        }
    }
    private ObservableCollection<CatalogoDTO>? _catalogosInativos = [];
    public ObservableCollection<CatalogoDTO>? CatalogosInativos
    {
        get => _catalogosInativos;
        set
        {
            _catalogosInativos = value;
            OnPropertyChanged(nameof(CatalogosInativos));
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
    private string isSearchVisible = "True";
    public string IsSearchVisible
    {
        get => isSearchVisible;
        set
        {
            isSearchVisible = value;
            OnPropertyChanged(nameof(IsSearchVisible));
        }
    }

     public ICommand GotoCriarCatalogoCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarCatalogoView");
    });

     public ICommand GotoCriarLoteCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CriarLoteView");
    });

     public ICommand GotoFuncionariosView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("FuncionariosView");
    });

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
                CatalogosAtivos = new ObservableCollection<CatalogoDTO>(result!.Where(c => c.CatalogoStatus == "a decorrer" && c.CatalogoId > 1
                || c.CatalogoStatus == "agendado" && c.CatalogoId > 1).OrderBy(c => c.CatalogoId));
                CatalogosInativos = new ObservableCollection<CatalogoDTO>(result!.Where(c => c.CatalogoStatus == "desativado" && c.CatalogoId > 1 ||
                c.CatalogoStatus == "encerrado" && c.CatalogoId > 1  ).OrderBy(c => c.CatalogoStatus == "desativado" ? 0 : 1));
                }
        }
    }

     public ICommand PesquisarCatalogosCommand => new Command(async () =>
    {
        await Pesquisar();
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
                Catalogos = new ObservableCollection<CatalogoDTO>(result!.Where(c => c.CatalogoTitulo.ToLower().Contains(Search.ToLower()) && c.CatalogoId != 1));
                IsSearchVisible = "False";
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