using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

[QueryProperty(nameof(LoteIdJson), "LoteIdJson")]
public class LoteViewModel() : BindableObject
{
readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    private string loteIdJson = string.Empty;

    public string LoteIdJson 
    {
        get => LoteIdJson;
        set
        {
            loteIdJson = value;
            if(!string.IsNullOrEmpty(loteIdJson))
            {
                Lote.LoteId = JsonSerializer.Deserialize<int>(loteIdJson);       
            }
        }
    }
    private LoteDTO lote = new();
    public LoteDTO Lote
    {
        get => lote;
        set
        {
            lote = value;
            OnPropertyChanged(nameof(Lote));
            Lotes = new ObservableCollection<LoteDTO>
            (LotesResult!.Where(l => l.LoteCatalogoFk == Lote.LoteCatalogoFk && l.LoteId != Lote.LoteId
            && l.LoteStatus == true ));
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
    private ObservableCollection<LoteDTO> lotesResult { get; set; } = [];
    public ObservableCollection<LoteDTO> LotesResult
    {
        get => lotesResult;
        set
        {
            lotesResult = value;
            OnPropertyChanged(nameof(LotesResult));
        }
    }

   
    public ICommand GetLoteCommand => new Command(async () =>
    {
        await Get();    
    });

    private async Task Get()
    {
        var url = $"{UrlPath.BaseUrlPath}/Buscar/lote/{Lote.LoteId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Lote = await JsonSerializer.DeserializeAsync<LoteDTO>(responseStream, options) ?? new LoteDTO();
            }
        }

        var url1 = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response1 = await client.GetAsync(url1);
        if (Response1.IsSuccessStatusCode)
        {
            using var responseStream = await Response1.Content.ReadAsStreamAsync();
            LotesResult = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options) ?? [];
            Lotes = new ObservableCollection<LoteDTO>
            (LotesResult!.Where(l => l.LoteCatalogoFk == Lote.LoteCatalogoFk && l.LoteId != Lote.LoteId && l.LoteStatus == true ));
        }
        

    }

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
     public ICommand GotoLeilaoViewCommand => new Command(async () =>
    {
        if(Lote.LoteId > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(Lote.LoteId);
            await Shell.Current.GoToAsync($"LoteView/LancesView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });
    public ICommand GotoLoteViewCommand => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"LoteView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });

}