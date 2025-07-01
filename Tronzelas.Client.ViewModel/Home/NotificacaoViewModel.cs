using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Client.DTO;
using Tronzelas.Client.ViewModel.Base;

namespace Tronzelas.Client.ViewModel.Home;

public class NotificacaoViewModel : BindableObject
{

    HttpClient client = new HttpClient();
    JsonSerializerOptions options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    private ObservableCollection<NotificacaoDTO> notificacoes { get; set; } = [];

    public ObservableCollection<NotificacaoDTO> Notificacoes
    {
        get => notificacoes;
        set
        {
            notificacoes = value;
            OnPropertyChanged(nameof(Notificacoes));
        }
    }

    public ICommand ListarNotificacoesCommand => new Command(async () =>
    {
        await ListarNotificacoes();
    });

    private async Task ListarNotificacoes()
    {
        var url = $"{UrlPath.BaseUrlPath}/listar/notificacoes";
        var response = await client.GetAsync(url);
        if (response.IsSuccessStatusCode)
        {
             using (var responseStream = await response.Content.ReadAsStreamAsync())
            {
                Notificacoes = await JsonSerializer.DeserializeAsync<ObservableCollection<NotificacaoDTO>>(responseStream, options);
            }
        }
       
    }

}
