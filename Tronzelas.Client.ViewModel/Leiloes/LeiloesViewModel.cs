using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Java.Util;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Leiloes;

public class LeiloesViewModel: BindableObject
{
    HttpClient client;
    JsonSerializerOptions options;

    public LeiloesViewModel()
    {
        client = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _= Listar();
    }

    private LeilaoDTO leilao = new();
    public LeilaoDTO Leilao
    {
        get => leilao;
        set
        {
            leilao = value;
            GotoLeilaoView.Execute(Leilao.LeilaoId);
        }
    }

    private LoteDTO lote = new LoteDTO();
    public LoteDTO? Lote
    {
        get => lote;
        set
        {
            lote = value;
            OnPropertyChanged(nameof(Lote));
        } 
    }

    private ObservableCollection<LeilaoDTO>? _leiloes = [];
    public ObservableCollection<LeilaoDTO>? Leiloes
    {
        get => _leiloes;
        set
        {
            _leiloes = value;
            OnPropertyChanged(nameof(Leiloes));
        }
    }

    private string leiloesSearch = String.Empty;
    public string LeiloesSearch
    {
        get => leiloesSearch;
        set
        {
            leiloesSearch = value;
            OnPropertyChanged(nameof(LeiloesSearch));
        }
    }

    public ICommand ListarLeiloesCommand => new Command(async () =>
    {
        await Listar();
    });

     private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/leiloes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Leiloes = await JsonSerializer.DeserializeAsync<ObservableCollection<LeilaoDTO>>(responseStream, options);
            }
        }
    }

     public ICommand GotoLeilaoView => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var leilaoIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"LeilaoView?leilaoIdJson={Uri.EscapeDataString(leilaoIdJson)}");
        }
    });

     public ICommand GotoMyLotesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("//LeiloesView/MyLotesView");
    });

    
}
