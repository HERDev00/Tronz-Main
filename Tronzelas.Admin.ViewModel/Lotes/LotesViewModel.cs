using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Lotes;

public class LotesViewModel: BindableObject
{
    private readonly HttpClient client = new HttpClient();
    private readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    private bool loteView;
    public bool LoteView
    {
        get => loteView;
        set
        {
            loteView = value;
            OnPropertyChanged(nameof(LoteView));
        }
    }
    private LoteDTO lote = new();
    public LoteDTO Lote
    {
        get => lote;
        set
        {
            lote = value;
            if (Lote.LoteId != 0)
            {
                LoteView = true;
            }
            else
            {
                LoteView = false;
            }
            OnPropertyChanged(nameof(Lote));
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
    private ClienteDTO cliente = new();
    public ClienteDTO Cliente
    {
        get => cliente;
        set
        {
            cliente = value;
            OnPropertyChanged(nameof(Cliente));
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
    private ObservableCollection<LoteDTO> lotes = [];
    public ObservableCollection<LoteDTO> Lotes
    {
        get => lotes;
        set
        {
            lotes = value;
            OnPropertyChanged(nameof(Lotes));
        }
    }
    public ICommand SelectionChangedCommand => new Command<LoteDTO>(async (loteSelecionado) =>
    {
        if (loteSelecionado != null)
        {
            Lote = loteSelecionado;
            var url = $"{UrlPath.BaseUrlPath}/buscar/cliente/{Lote.LoteVendedorFk}";
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                using var responseStream = await response.Content.ReadAsStreamAsync();
                Cliente = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options) ?? new ClienteDTO();
            }
        }
    });
    public ICommand ListarLotesCommand => new Command(async () => await Listar());

    private async Task Listar()
    {
        
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            LotesResult = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options) ?? [];
            Lotes = new ObservableCollection<LoteDTO>(LotesResult!.Where(l => l.LoteStatus == true  && l.LoteCatalogoFk == 1));
        }
        url = $"{UrlPath.BaseUrlPath}/buscar/cliente/{Lote.LoteVendedorFk}";
        response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            Cliente = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options) ?? new ClienteDTO();
        }
        
    }
     public ICommand PesquisarCommand => new Command(async () =>
    {
        await Pesquisar();
        if(string.IsNullOrEmpty(Search))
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
                (result!.Where(l => l.LoteMarca.ToLower().Contains(Search.ToLower()) && l.LoteStatus == true && l.LoteId != Lote.LoteId||
                l.LoteModelo.ToLower().Contains(Search.ToLower()) && l.LoteStatus == true && l.LoteId != Lote.LoteId||
                l.LoteMatricula.ToLower().Contains(Search.ToLower()) && l.LoteStatus == true && l.LoteId != Lote.LoteId||
                l.LoteMarca.ToLower().Contains(Search.ToLower()) && l.LoteStatus == true && l.LoteId != Lote.LoteId));
            }
        }
    }

    public ICommand GotoEditarLoteCommand => new Command(async () =>
    {
        var LoteIdJson = JsonSerializer.Serialize(Lote.LoteId);
        await Shell.Current.GoToAsync($"EditarLoteView?loteIdJson={Uri.EscapeDataString(LoteIdJson)}");
    });
    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
}

