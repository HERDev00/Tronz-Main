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

    private HubConnection connection;
    readonly HttpClient client = new();
    readonly JsonSerializerOptions options = new() { PropertyNameCaseInsensitive = true };
    private string loteIdJson = string.Empty;
    public string LoteIdJson
    {
        get => LoteIdJson;
        set
        {
            loteIdJson = value;
            if (!string.IsNullOrEmpty(loteIdJson))
            {
                Leilao.LeilaoLoteFk = JsonSerializer.Deserialize<int>(loteIdJson);
            }
        }
    }

    private ObservableCollection<LanceDTO> lances { get; set; } = [];
    public ObservableCollection<LanceDTO> Lances
    {
        get => lances;
        set
        {
            lances = value;
            OnPropertyChanged(nameof(Lances));
        }
    }

    private LeilaoDTO leilao = new LeilaoDTO();
    public LeilaoDTO Leilao
    {
        get => leilao;
        set
        {
            leilao = value;
            OnPropertyChanged(nameof(Leilao));
        }
    }

    private LanceDTO lance = new LanceDTO();
    public LanceDTO? Lance
    {
        get => lance;
        set
        {
            lance = value;
            OnPropertyChanged(nameof(Lance));
        }
    }

    private double novoLance = 0;
    public double NovoLance
    {
        get => novoLance;
        set
        {
            novoLance = value;
            OnPropertyChanged(nameof(NovoLance));
        }
    }

    public ICommand ConectarCommand => new Command(async () =>
    {
        await GetLeilao();
        await GetLances();
        await Conectar();
        if (connection.State == HubConnectionState.Connected)
        {
            await Shell.Current.DisplayAlert("Sucesso", "Conexão iniciada", "Ok");

            await connection.InvokeAsync("AdicionarAoLeilao", Leilao.LeilaoLoteFk.ToString(), new ClienteDTO
            {
                ClienteNome = "Cliente",
                ClienteAvatar = "Avatar",
                ClienteId = 1
            });
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Erro ao iniciar conexão", "Ok");
        }

    });
    
   private async Task Conectar()
    {
        string? id = await SecureStorage.Default.GetAsync("idUsuario");
        string? avatar = await SecureStorage.Default.GetAsync("avatarUsuario");
        string? nome = await SecureStorage.Default.GetAsync("nomeUsuario");
        connection = new HubConnectionBuilder()
            .WithUrl($"{UrlPath.BaseUrlPath}/leilaoHub")
            .Build();
        connection.On<LanceDTO>("LanceRecebido", (lance) =>
           {
               Lances.Add(lance);
               Leilao.LeilaoLanceactual = lance.LanceValor;

           });

        connection.Closed += async (error) =>
           {
               await Task.Delay(new Random().Next(0, 5) * 1000);
               await connection.StartAsync();
           };
        try
        {
            await connection.StartAsync();
            await Shell.Current.DisplayAlert("Sucesso", "conexão iniciada", "Ok");
            await connection.InvokeAsync("AdicionarAoLeilao", Leilao.LeilaoLoteFk.ToString(), new ClienteDTO
            { ClienteNome = nome, ClienteAvatar = avatar, ClienteId = int.Parse(id) });

        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro iniciando conexão: {ex.Message}", "Ok");

        }
    }

    private async Task GetLeilao()
    {
        var url = $"{UrlPath.BaseUrlPath}/visualizar/leilao/lote/{Leilao.LeilaoLoteFk}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Leilao = await JsonSerializer.DeserializeAsync<LeilaoDTO>(responseStream, options);
            }
        }

    }
    private async Task GetLances()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lances";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LanceDTO>>(responseStream, options);
                Lances = new ObservableCollection<LanceDTO>
                (result!.Where(l => l.Leilao.LeilaoLoteFk == Leilao.LeilaoLoteFk));
            }
        }

    }

    public ICommand GoBackCommand => new Command(async () =>
   {
       await Shell.Current.GoToAsync("..");
   });

}
