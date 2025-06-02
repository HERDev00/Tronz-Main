using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Model;

public class LeilaoModelResponse
{

    public LeilaoModel Leilao { get; set; } = new();
    public LoteModel Lote { get; set; } = new();
    public FotoModel Foto { get; set; } = new();

}
