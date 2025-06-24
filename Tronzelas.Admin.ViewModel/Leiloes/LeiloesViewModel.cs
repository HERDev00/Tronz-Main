using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.AspNetCore.SignalR.Client;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Leiloes;
[QueryProperty(nameof(LoteIdJson), "LoteIdJson")]

public class LeiloesViewModel : BindableObject
{

     HttpClient Admin;
    JsonSerializerOptions options;

    public LeiloesViewModel()
    {
        Admin = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _= Listar();
    }

    private string loteIdJson = string.Empty;

    public string LoteIdJson
    {
        get => loteIdJson;
        set
        {
            loteIdJson = value;
            if (string.IsNullOrEmpty(loteIdJson))
            {
                Leilao.LeilaoLoteFk = JsonSerializer.Deserialize<int>(loteIdJson);
            }
        }
    }

    private FotoDTO foto = new();
    public FotoDTO Foto
    {
        get => foto;
        set
        {
            foto = value;
            OnPropertyChanged(nameof(Foto));
        }
    }

    private LeilaoDTO leilao = new();
    public LeilaoDTO Leilao
    {
        get => leilao;
        set
        {
            leilao = value;
            GotoLeilaoView.Execute(Leilao.Lote.LoteId);
            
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
    private ObservableCollection<LoteDTO>? _lotes = [];
    public ObservableCollection<LoteDTO>? Lotes
    {
        get => _lotes;
        set
        {
            _lotes = value;
            OnPropertyChanged(nameof(Lotes));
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
        var url1 = $"{UrlPath.BaseUrlPath}/listar/leiloes";
        var Response1 = await Admin.GetAsync(url1);
        if (Response1.IsSuccessStatusCode)
        {
            using var responseStream = await Response1.Content.ReadAsStreamAsync();
            var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LeilaoDTO>>(responseStream, options);
            Leiloes = new ObservableCollection<LeilaoDTO>(result!.Where(l => l.LeilaoEstado == true));
        }

    }
    
    public ICommand GotoLoteViewCommand => new Command<int>(async (int id) =>
    {
        if(id > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"LanceView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });

     public ICommand GotoLeilaoView => new Command<int>(async (int id) =>
    {
      if (id > 0)
      {
        var LoteIdJson = JsonSerializer.Serialize(id);
        Leilao = new();
        await Shell.Current.GoToAsync($"LancesView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
      }
  });

}
