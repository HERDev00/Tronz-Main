using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Microsoft.AspNetCore.SignalR.Client;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;
[QueryProperty(nameof(LoteIdJson), "LoteIdJson")]
public class LeilaoViewModel() : BindableObject
{
    private HubConnection? connection ;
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
                Leilao.LeilaoLoteFk = JsonSerializer.Deserialize<int>(loteIdJson);       
            }
        }
    }
    private ObservableCollection<ClienteDTO> participantes { get; set; } = [];
    public ObservableCollection<ClienteDTO> Participantes
    {
        get => participantes;
        set
        {
            participantes = value;
            OnPropertyChanged(nameof(Participantes));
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

    private LanceDTO? lance = new();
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
    private bool isLoading { get; set; } = true;
    public bool IsLoading
    {
        get => isLoading;
        set
        {
            isLoading = value;
            OnPropertyChanged(nameof(IsLoading));
        }
    }

    
    
    public ICommand ConectarCommand => new Command(async () =>
    {
        string? id = await SecureStorage.Default.GetAsync("idUsuario") ?? string.Empty;
        string? avatar = await SecureStorage.Default.GetAsync("avatarUsuario") ?? string.Empty;
        string? nome = await SecureStorage.Default.GetAsync("nomeUsuario") ?? string.Empty;
        IsLoading = true;
        OnPropertyChanged(nameof(IsLoading));
        await Conectar();
        if (connection?.State == HubConnectionState.Connected)
        {
            await GetLeilao();
            await GetLances();
            await connection.InvokeAsync("AdicionarAoLeilao", Leilao.LeilaoLoteFk.ToString(), new ClienteDTO
        { ClienteNome = nome, ClienteAvatar = avatar, ClienteId = int.Parse(id) });
        }
        else
        {
            await Shell.Current.DisplayAlert("Erro", "Erro ao iniciar conexão", "Ok");
        }
        IsLoading = false;
        OnPropertyChanged(nameof(IsLoading));

    });
    private async Task Conectar()
    {
        string? id = await SecureStorage.Default.GetAsync("idUsuario") ?? string.Empty;
        string? avatar = await SecureStorage.Default.GetAsync("avatarUsuario") ?? string.Empty;
        string? nome = await SecureStorage.Default.GetAsync("nomeUsuario") ?? string.Empty;
        connection = new HubConnectionBuilder()
            .WithUrl($"{UrlPath.BaseUrlPath}/leilaoHub")
            .Build();
        await connection.StartAsync();
        connection.On<LanceDTO>("LanceRecebido" + Leilao.LeilaoId.ToString(), (lance) =>
           {
               Lances.Add(lance);
               OnPropertyChanged(nameof(Lances));      
           });
        connection.On<ClienteDTO, string>("ClienteEntrou", (cliente, leilaoId) =>
        {
            if (leilaoId == Leilao.LeilaoLoteFk.ToString())
            {
                Participantes.Add(cliente);
                OnPropertyChanged(nameof(Participantes));
            }

        });

        connection.On<ClienteDTO, string>("ClienteSaiu", (cliente, leilaoId) =>
        {
            if (leilaoId == Leilao.LeilaoLoteFk.ToString())
            {
                Participantes.Remove(cliente);
                OnPropertyChanged(nameof(Participantes));
            }
        });
           connection.Closed += async (error) =>
           {
                await connection.InvokeAsync("RemoverDoLeilao", Leilao.LeilaoLoteFk.ToString(), new ClienteDTO
                {
                    ClienteNome = nome,
                    ClienteAvatar = avatar,
                    ClienteId = int.Parse(id)
                });

               await Task.Delay(new Random().Next(0, 5) * 1000);
               await connection.StartAsync();
           };
       
    }


    public ICommand DarLanceCommand => new Command(async () =>
    {
        IsLoading = true;
        await DarLance();
        IsLoading = false;

    });
    public ICommand RefreshCommand => new Command(async () =>
    {
        await GetLeilao();
        await GetLances();
    });

     private async Task DarLance()
    {

        try
        {

            string? id = await SecureStorage.Default.GetAsync("idUsuario");
            string? avatar = await SecureStorage.Default.GetAsync("avatarUsuario");
            string? nome = await SecureStorage.Default.GetAsync("nomeUsuario");
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(avatar) || string.IsNullOrEmpty(nome))
            {
                await Shell.Current.DisplayAlert("Erro", "Os seus dados não foram encontrados", "OK");
                return;
            }
            if (NovoLance <= 0)
            {
                await Shell.Current.DisplayAlert("Erro", "O valor do lance deve ser maior que zero", "OK");
                return;
            }
            if (NovoLance < Leilao.LeilaoLanceactual)
            {
                await Shell.Current.DisplayAlert("Erro", "O valor do lance deve ser maior que o valor inicial do leilão", "OK");
                return;
            }
            Lance!.Cliente = new ClienteDTO 
            {
                ClienteId = int.Parse(id),
                ClienteAvatar = avatar,
                ClienteNome = nome

            };
            Lance.Leilao = Leilao;
            Lance.LanceValor = NovoLance;
            Lance.LanceData = DateTime.Now.ToUniversalTime();

            var url = $"{UrlPath.BaseUrlPath}/fazer/lance";
            var json = JsonSerializer.Serialize<LanceDTO>(Lance, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                await connection!.InvokeAsync("DarLance", Leilao.LeilaoId.ToString(), Lance);
            }
            else
            {
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro enviando lance: {ex.Message}", "Ok");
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
                Leilao = await JsonSerializer.DeserializeAsync<LeilaoDTO>(responseStream, options) ?? new();
            }
        }

    }
    private async Task GetLances()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/lances/leilao/{Leilao.LeilaoId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                var result = await JsonSerializer.DeserializeAsync<ObservableCollection<LanceDTO>>(responseStream, options);
                foreach (var lance in result ?? [])
                {
                    if (lance.Cliente != null && !Participantes.Any(c => c.ClienteId == lance.Cliente.ClienteId))
                    {
                        Participantes.Add(lance.Cliente);
                        Lances.Add(lance);
                    }
                }
                OnPropertyChanged(nameof(Lances));
                
            }
        }

    }

     public ICommand GoBackCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync("..");
    });
}
