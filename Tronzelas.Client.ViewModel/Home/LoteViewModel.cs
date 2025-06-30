using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;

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

    }

    public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
     public ICommand GotoLeilaoViewCommand => new Command(async () =>
    {
        if(Lote.LoteId > 0)
        {
            string? id = await SecureStorage.Default.GetAsync("idUsuario") ?? string.Empty;
            if (int.Parse(id) == Lote.LoteVendedorFk)
            {
                await Shell.Current.DisplayAlert("Erro", "Não podes participar deste leilão, este veículo foi submetido por si.", "Ok");
                return;
            }
            var LoteIdJson = JsonSerializer.Serialize(Lote.LoteId);
            await Shell.Current.GoToAsync($"LoteView/LeilaoView?LoteIdJson={Uri.EscapeDataString(LoteIdJson)}");
        }
    });

}
