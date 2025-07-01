using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Home;

[QueryProperty(nameof(CatalogoIdJson), "catalogoIdJson")]

public class CatalogoViewModel : BindableObject
{
    readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    
    bool visiblidade = false;
    public bool Visiblidade
    {
        get => visiblidade;
        set
        {
            if (catalogo.CatalogoStatus == "desativada") Visiblidade = true;
            else Visiblidade = false;
            visiblidade = value;
            OnPropertyChanged(nameof(Visiblidade));
        }
    }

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
            if (GerirLotes is true)
            {
                AdicionarAoCatalogoCommand.Execute(Lote.LoteId);
            }
            else
            { 
                GotoLoteViewCommand.Execute(Lote.LoteId);
                
            }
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
    
    private LoteDTO lotevalido = new();
    public LoteDTO LoteValido
    {
        get => lotevalido;
        set
        {
            lote = value;
            if (GerirLotes is true)
            {
                AdicionarAoCatalogoCommand.Execute(Lote.LoteId);
            }
            else
            { 
               GotoLoteViewCommand.Execute(Lote.LoteId);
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
    private bool gerirlotes = false;
    public bool GerirLotes
    {
        get => gerirlotes;
        set
        {
            gerirlotes = value;
            OnPropertyChanged(nameof(GerirLotes));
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
    private string image1 = String.Empty;
    public string Image1
    {
        get => image1;
        set
        {
            image1 = value;
            OnPropertyChanged(nameof(Image1));
        }
    }
    private string image2 = String.Empty;
    public string Image2
    {
        get => image2;
        set
        {
            image2 = value;
            OnPropertyChanged(nameof(Image2));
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
   
    

    public ICommand ListarLotesCommand => new Command(async () =>
    {
        await Listar();
        await ListarLotesValidos();

    });
    
    private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/visualizar/catalogo/{Catalogo.CatalogoId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using var responseStream = await Response.Content.ReadAsStreamAsync();
            var catalogo = await JsonSerializer.DeserializeAsync<CatalogoDTO>(responseStream, options);
            if (catalogo is not null)
            {
                Catalogo = catalogo;
            }
        }
        if (Catalogo is null)
        {
            return;
        }
        var url1 = $"{UrlPath.BaseUrlPath}/listar/lotes/catalogo/{Catalogo.CatalogoId}";
        var Response1 = await client.GetAsync(url1);
        if (Response1.IsSuccessStatusCode)
        {
            using var responseStream = await Response1.Content.ReadAsStreamAsync();
            var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
            Lotes = new ObservableCollection<LoteDTO>(result!);
        }

    }
    private async Task ListarLotesValidos()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes/catalogo/{1}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
                LotesValidos = new ObservableCollection<LoteDTO>(result!);
            }
        }
    }
    
     public ICommand PesquisarCatalogosCommand => new Command(async () =>
    {
        await PesquisarLotes();
        if(string.IsNullOrEmpty(Search))
        {
            await Listar();
        }
    });

    public ICommand GotoEditarCatalogo => new Command(async () =>
    {
        var CatalogoIdJson = JsonSerializer.Serialize<int>(Catalogo.CatalogoId);
        await Shell.Current.GoToAsync($"EditarCatalogoView?CatalogoIdJson={Uri.EscapeDataString(CatalogoIdJson)}");
    });
    
     private async Task PesquisarLotes()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes/catalogo/{Catalogo.CatalogoId}";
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
                l.LoteMarca.ToLower().Contains(Search.ToLower())));
            }
        }
    }
    
    public ICommand AdicionarAoCatalogoCommand => new Command<int>(async id =>
    {
        var url = $"{UrlPath.BaseUrlPath}/editar/lote";
        var json = JsonSerializer.Serialize(new LoteDTO{ LoteId = id, LoteCatalogoFk = Catalogo.CatalogoId, LoteStatus = true }, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var Response = await client.PutAsync(url, content);
        if (Response.IsSuccessStatusCode)
        {
            await Listar();
            await ListarLotesValidos();
        }
    });
     public ICommand RemoverDoCatalogoCommand => new Command<int>(async id =>
    {
        var url = $"{UrlPath.BaseUrlPath}/editar/lote";
        var json = JsonSerializer.Serialize(new LoteDTO{ LoteId = id, LoteCatalogoFk = 1, LoteStatus = true }, options);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var Response = await client.PutAsync(url, content);
        if (Response.IsSuccessStatusCode)
        {
            await Listar();
            await ListarLotesValidos();
        }
    });
    
    public ICommand IniciarLeilaoCommand => new Command(async () =>
    {
        if (Catalogo.CatalogoId > 0)
        {
            if (Catalogo.CatalogoStatus == "agendado")
            {
                await IniciarLeilao();
            }
            else if (Catalogo.CatalogoStatus == "em andamento")
            {
                await FecharLeilao();
            }
            else
            {
                await Shell.Current.DisplayAlert("Erro", "O catálogo não está agendado para leilão.", "OK");
                return;
            }
            await IniciarLeilao();
        }
    });
    private async Task IniciarLeilao()
    {
        
        var url = $"{UrlPath.BaseUrlPath}/iniciar/leilao/{Catalogo.CatalogoId}";
        var Response = await client.PostAsync(url, null);
        if (Response.IsSuccessStatusCode)
        {
            await Shell.Current.DisplayAlert("Sucesso", "Leilão iniciado com sucesso", "Ok");
            Catalogo.CatalogoStatus = "Em Andamento";
            await Shell.Current.GoToAsync("..");
            return;
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Não foi possível iniciar o leilão", "Ok");
            return;
        }
    }
    private async Task FecharLeilao()
    {
        var url = $"{UrlPath.BaseUrlPath}/fechar/leilao/{Catalogo.CatalogoId}";
        var Response = await client.PostAsync(url, null);
        if (Response.IsSuccessStatusCode)
        {
            await Shell.Current.DisplayAlert("Sucesso", "Leilão encerrado com sucesso", "Ok");
            Catalogo.CatalogoStatus = "Encerrado";
            await Shell.Current.GoToAsync("..");
            return;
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
