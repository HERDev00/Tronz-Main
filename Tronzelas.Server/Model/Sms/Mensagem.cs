using System;
using System.Text.Json.Serialization;

namespace Tronzelas.Server.Model.Sms;

public class Mensagem
{
    [JsonPropertyName("api_key_app")]
    public string ApiKeyApp { get; set; } = "prdab1a40e0dcf3676a278ea87d5e";

    [JsonPropertyName("phone_number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [JsonPropertyName("message_body")]
    public string MessageBody { get; set; } = string.Empty;

}
