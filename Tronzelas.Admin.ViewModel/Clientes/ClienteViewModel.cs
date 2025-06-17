using System;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using Tronzelas.Admin.ViewModel.Base;
using Tronzelas.Client.DTO;

namespace Tronzelas.Admin.ViewModel.Clientes;

[QueryProperty(nameof(ClienteIdJson), "ClienteIdJson")]

public class ClienteViewModel : BindableObject
{

    readonly HttpClient client = new ();
    readonly JsonSerializerOptions options = new () {PropertyNameCaseInsensitive = true};

    private ClienteDTO cliente = new();
    public ClienteDTO Cliente
    {
        get => cliente;
        set
        {
            cliente = value;
            OnPropertyChanged(nameof(Cliente));
        }
    }

    private string operacao = string.Empty;
    public string Operacao
    {
        get => operacao;
        set
        {
            OnPropertyChanged(nameof(Cliente.ClienteEstadoconta));
            if (Cliente.ClienteEstadoconta == "banida") operacao = "Desbanir";
            else if (Cliente.ClienteEstadoconta == "ativada") operacao = "banir";
        }
    }

    private string clienteIdJson = string.Empty;
    public string ClienteIdJson 
    {
        get => clienteIdJson;
        set
        {
            clienteIdJson = value;
            if(!string.IsNullOrEmpty(clienteIdJson))
            {
                Cliente.ClienteId = JsonSerializer.Deserialize<int>(clienteIdJson);       
            }
        }
    }

    public ICommand ValidarCommand => new Command(async () =>
    {
        
        try
        {
            if (Cliente.ClienteId < 1)
            {
                await Shell.Current.DisplayAlert("Erro", "Cliente não encontrado.", "Ok");
                return;
            }

            if (Cliente.ClienteEstadoconta=="desativada")
            {
                Cliente.ClienteEstadoconta = "ativada";
                var url = $"{UrlPath.BaseUrlPath}/editar/perfil";  
                var json = JsonSerializer.Serialize(Cliente, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync(url, content);
                if(response.IsSuccessStatusCode)
                {
                    await Shell.Current.DisplayAlert("Sucesso", "Conta ativada com sucesso.", "Ok");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
                await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
                }
            }
            else if (Cliente.ClienteEstadoconta == "ativada")
            {
                await Shell.Current.DisplayAlert("Info", "A conta já está ativa.", "Ok");
            }
            else 
            {  
                await Shell.Current.DisplayAlert("Info", "Esta conta está banida", "Ok");
            }
        }
        catch (Exception ex) when (ex is NullReferenceException || ex is ArgumentException)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro de dados: {ex.Message}", "Ok");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "Ok");
        }

    });

    public ICommand BanirCommand => new Command(async () =>
    {
        try
        {
            if (Cliente.ClienteId < 1)
            {
                await Shell.Current.DisplayAlert("Erro", "Cliente não encontrado.", "Ok");
                return;
            }

            if (Cliente.ClienteEstadoconta == "ativada")
            {
                Cliente.ClienteEstadoconta = "banida";
            }
            else if (Cliente.ClienteEstadoconta == "banida")
            {
                Cliente.ClienteEstadoconta = "ativada";
            }
            else
            {
                await Shell.Current.DisplayAlert("Info", "Esta conta está desativada", "Ok");
            }
            var url = $"{UrlPath.BaseUrlPath}/editar/perfil";  
            var json = JsonSerializer.Serialize(Cliente, options);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            if(response.IsSuccessStatusCode)
            {
                if (Cliente.ClienteEstadoconta == "banida")
                {
                    await Shell.Current.DisplayAlert("Sucesso", "Conta banida com sucesso.", "Ok");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Sucesso", "Conta ativada com sucesso.", "Ok");
                }
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                string errorMessage = $"Erro: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}";
            await Shell.Current.DisplayAlert("ErroMessage", $": {errorMessage}", "OK");
            }
        }
        catch (Exception ex) when (ex is NullReferenceException || ex is ArgumentException)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro de dados: {ex.Message}", "Ok");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Erro", $"Erro ao conectar com o servidor: {ex.Message}", "Ok");
        }
    });

    public ICommand GoBackCommand => new Command(async() =>
    {
        await Shell.Current.GoToAsync("..");
    });  

    public ICommand GetClienteCommand => new Command(async() => 
    {
        await Get();
    });

    private async Task Get()
    {
        var url = $"{UrlPath.BaseUrlPath}/buscar/cliente/{Cliente.ClienteId}";
        var Response = await client.GetAsync(url);
        if (Response.IsSuccessStatusCode)
        {
            using (var responseStream = await Response.Content.ReadAsStreamAsync())
            {
                Cliente = await JsonSerializer.DeserializeAsync<ClienteDTO>(responseStream, options) ?? new ClienteDTO();
            }
        }
    }

}
