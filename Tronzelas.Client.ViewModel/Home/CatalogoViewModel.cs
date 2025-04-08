using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;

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
            GotoLoteView.Execute(Lote.LoteId);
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
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Catalogo = await JsonSerializer.DeserializeAsync<CatalogoDTO>(responseStream, options);
            }
        }
        var url1 = $"{UrlPath.BaseUrlPath}/listar/lotes/c{Catalogo.CatalogoId}";
        var Response1 = await client.GetAsync(url1);
        if (Response1.IsSuccessStatusCode)
        {
            using (var responseStream = await Response1.Content.ReadAsStreamAsync())
            {
                Lotes = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
            }
        }

    }

    public ICommand GoToHomeView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("HomeView");
    });

    public ICommand GotoLoteView => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"LoteView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });
    
}
