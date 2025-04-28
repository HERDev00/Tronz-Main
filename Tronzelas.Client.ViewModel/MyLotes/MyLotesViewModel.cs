using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.MyLotes;

public class MyLotesViewModel() : BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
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
    public ICommand ListarLotesCommand => new Command(async () =>
   {
       await Listar();
   });

    private async Task Listar()
    {
        var idUsuario = await SecureStorage.Default.GetAsync("idUsuario");
        int vendedorFk = int.Parse(idUsuario);
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
                Lotes = new ObservableCollection<LoteDTO>(result.Where(l => l.LoteVendedorFk == vendedorFk));
            }
        }
    }

    public ICommand GotoSubmeterLoteViewCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("MyLotesView/SubmeterLoteView");
    });

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });

    public ICommand GotoLoteViewCommand => new Command<int>(async (int id) =>
    {
        if (id > 0)
        {
            var LoteIdJson = JsonSerializer.Serialize(id);
            await Shell.Current.GoToAsync($"MyLotesView/LoteView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });
}
