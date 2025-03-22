using System;
using System.Text.Json.Serialization;

namespace Tronzelas.Server.Model.Sms;

public class Mensagem
{
    [JsonPropertyName("accao")]
    public string Accao { get; set; } = "enviar_sms";

    [JsonPropertyName("chave entidade")]
    public string ChaveEntidade { get; set; } = "f6gsT5YHsdd6656ec2FSJeE5K52";

    [JsonPropertyName("destinatario")]
    public string Destinatario { get; set; } = string.Empty;

    [JsonPropertyName("descricao_sms")]
    public string DescricaoSMS { get; set; } = string.Empty;

}
