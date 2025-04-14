using System;
using System.Text;
using System.Text.Json;
using Tronzelas.Server.Model.Sms;

namespace Tronzelas.Server.Service.Sms;

public class SMSService : ISMS
{

    HttpClient client; 

    JsonSerializerOptions options;

    public SMSService()
    {
        
        client = new HttpClient {BaseAddress = new Uri("https://www.telcosms.co.ao/") };
        options = new JsonSerializerOptions() { PropertyNameCaseInsensitive = true };

    }

    public async Task<SMSResponse?> EnviarSMS(EnviarMensagem mensagem)
    {

        string json = JsonSerializer.Serialize<EnviarMensagem>(mensagem, options);
        StringContent content = new(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync("api/v2/send_message", content);

        if(response.IsSuccessStatusCode)
        {
            using var responseStream = await response.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<SMSResponse>(responseStream, options);
        }
        return null;
       
    }
}
