using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.Main.BaseURL;

namespace Tronzelas.Client.ViewModel.Leiloes;

public class LeiloesViewModel (): BindableObject
{
    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };
    private ObservableCollection<CatalogoDTO> _catalogos;
    public ObservableCollection<CatalogoDTO> Catalogos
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
        var url = UrlPath.BaseUrlPath + "api/Catalogo";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            var content = await Response.Content.ReadAsStreamAsync();
            Catalogos = await JsonSerializer.DeserializeAsync<ObservableCollection<CatalogoDTO>>(content, options);
        }
    });
}