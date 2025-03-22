using System;
using System.Text.Json.Serialization;

namespace Tronzelas.Server.Model.Sms;

public class SMSResponse
{

    [JsonPropertyName("successo")]
    public bool Sucesso { get; set; } 

    [JsonPropertyName("mensagem")]
    public string Mensagem { get; set; } = string.Empty;

    [JsonPropertyName("custo")]
    public int Custo { get; set; } 

}
