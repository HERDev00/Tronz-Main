using System;

namespace Tronzelas.Admin.ViewModel.ValidarLotes;


public class ValidarLotesViewModel() : BindableObject
{
    HttpClient client = new();
    JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };

    private ObservableCollection<LoteDTO> lotes = new();
    public ObservableCollection<LoteDTO> Lotes
    {
        get => lotes;
        set
        {
            lotes = value;
            OnPropertyChanged(nameof(Lotes));
        }
    }

    public ICommand ListarLotesCommand => new Command(async () => await Listar());

    private async Task Listar()
    {
        var idUsuario = await SecureStorage.Default.GetAsync("idUsuario");
        int vendedorFk = int.Parse(idUsuario);
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes/v{vendedorFk}";
        var response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            Lotes = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
        }
    }

    public ICommand GoToLoteViewCommand => new Command<LoteDTO>(async (loteSelecionado) =>
    {
        if (loteSelecionado != null)
        {
            var loteJson = JsonSerializer.Serialize(loteSelecionado);
            await Shell.Current.GoToAsync($"ValidarLotesView/LoteView?LoteJson={Uri.EscapeDataString(loteJson)}");
        }
    });

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("ValidarLotesView/LoteView");
    });
}