using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.BaseURL;

namespace Tronzelas.Client.ViewModel.Catalogo;

public class CatalogoViewModel : BindableObject
{

    HttpClient client;
    JsonSerializerOptions options;

    public CatalogoViewModel()
    {
        client = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _= Listar();
    }

   

    private ObservableCollection<LoteDTO> _lotes = [];
    public ObservableCollection<LoteDTO> Lotes
    {
        get => _lotes;
        set
        {
            _lotes = value;
            OnPropertyChanged(nameof(Lotes));
        }
    }

    public ICommand ListarLotesCommand => new Command(async () =>
    {
        await Listar();
    });

     private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lotes";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Lotes = await JsonSerializer.DeserializeAsync<ObservableCollection<LoteDTO>>(responseStream, options);
            }
        }
    }

     public ICommand GotoCatalogoView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CatalogoView");
    });
}
