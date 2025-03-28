using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;

public class HomeViewModel: BindableObject
{
    HttpClient client;
    JsonSerializerOptions options;

    public HomeViewModel()
    {
        client = new HttpClient();
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
        _= Listar();
    }

   

    private ObservableCollection<CatalogoDTO>? _catalogos = [];
    public ObservableCollection<CatalogoDTO>? Catalogos
    {
        get => _catalogos;
        set
        {
            _catalogos = value;
            OnPropertyChanged(nameof(Catalogos));
        }
    }

    public ICommand ListarCatalogosCommand => new Command(async () =>
    {
        await Listar();
    });

     private async Task Listar()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/catalogos";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Catalogos = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(responseStream, options);
            }
        }
    }

     public ICommand GotoCatalogoView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("CatalogoView");
    });

     public ICommand GotoMyLotesView => new Command(async () =>
    {
        await Shell.Current.GoToAsync("MyLotesView");
    });

    
}