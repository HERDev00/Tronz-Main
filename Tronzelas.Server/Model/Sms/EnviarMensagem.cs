using System;
using System.Text.Json.Serialization;
using Tronzelas.Server.Model.Sms;

namespace Tronzelas.Server.Service.Sms;

public class EnviarMensagem
{

    [JsonPropertyName("message")]
    public required Mensagem Mensagem { get; set; } 

}
