using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

[QueryProperty(nameof(CatalogoIdJson), "catalogoIdJson")]

public class CatalogoViewModel() : BindableObject
{
    readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    private CatalogoDTO catalogo = new();
    public CatalogoDTO Catalogo
    {
        get => catalogo;
        set
        {
            catalogo = value;
            OnPropertyChanged(nameof(Catalogo));
        }
    }

    private LoteDTO lote = new();
    public LoteDTO Lote
    {
        get => lote;
        set
        {
            lote = value;
            GotoLoteViewCommand.Execute(Lote.LoteId);
        }
    }

     private string lotesSearch = String.Empty;
    public string LotesSearch
    {
        get => lotesSearch;
        set
        {
            lotesSearch = value;
            OnPropertyChanged(nameof(LotesSearch));
        }
    }

    private string catalogoIdJson = string.Empty;
    public string CatalogoIdJson
    {   
        get => catalogoIdJson;
        set
        {
            catalogoIdJson = value;
             if(!string.IsNullOrEmpty(catalogoIdJson))
            {
            Catalogo.CatalogoId = JsonSerializer.Deserialize<int>(catalogoIdJson);

            }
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

    private ObservableCollection<LoteDTO> lotesValidos { get; set; } = [];
    public ObservableCollection<LoteDTO> LotesValidos
    {
        get => lotesValidos;
        set
        {
            lotesValidos = value;
            OnPropertyChanged(nameof(LotesValidos));
        }
    }
    

    public ICommand ListarLotesCommand => new Command(async () =>
    {
        await Listar();
    });

    private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/visualizar/catalogo/{Catalogo.CatalogoId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using var responseStream = await Response.Content.ReadAsStreamAsync();
            Catalogo = await JsonSerializer.DeserializeAsync<CatalogoDTO>(responseStream, options);
        }
         var url1 = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response1 = await client.GetAsync(url1);
        if (Response1.IsSuccessStatusCode)
        {
            using var responseStream = await Response1.Content.ReadAsStreamAsync();
            var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
            Lotes = new ObservableCollection<LoteDTO>
            (result!.Where(l => l.LoteCatalogoFk == Catalogo.CatalogoId) );
        }

    }
    
     public ICommand ListarLotesValidosCommand => new Command(async () =>
    {
        await ListarLotesValidos();
      
    });


     private async Task ListarLotesValidos()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
                LotesValidos = new ObservableCollection<LoteDTO>(result!.Where(l => l.LoteCatalogoFk == 1 && l.LoteStatus == true));
            }
        }
    }

   public ICommand PesquisarLotesCommand => new Command(async () =>
    {
        await Pesquisar();
        if (string.IsNullOrEmpty(LotesSearch))
        {
            await Listar();
        }
    });
     private async Task Pesquisar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
                Lotes = new ObservableCollection<LoteDTO>
                (result!.Where(l => l.LoteCatalogoFk == Catalogo.CatalogoId && l.LoteMarca.ToLower().Contains(LotesSearch.ToLower()) || 
                l.LoteCatalogoFk == Catalogo.CatalogoId && l.LoteModelo.ToLower().Contains(LotesSearch.ToLower()) ||
                l.LoteCatalogoFk == Catalogo.CatalogoId && l.LoteMatricula.ToLower().Contains(LotesSearch.ToLower()) ||
                l.LoteCatalogoFk == Catalogo.CatalogoId && l.LoteMarca.ToLower().Contains(LotesSearch.ToLower()) ));
            }
        }
    }

    

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

    public ICommand GotoLoteViewCommand => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"LoteView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });

    public ICommand GotoCriarLoteView => new Command(async () =>
    {
        var CatalogoIdJson = JsonSerializer.Serialize(Catalogo.CatalogoId);
        await Shell.Current.GoToAsync($"CriarLoteView?CatalogoIdJson={Uri.EscapeDataString(CatalogoIdJson)}");
    });


    
}
