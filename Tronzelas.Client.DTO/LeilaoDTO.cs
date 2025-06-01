using System;

namespace Tronzelas.Client.DTO;

public class LeilaoDTO
{
    public int LeilaoId { get; set; }

    public double LeilaoLanceactual { get; set; } = 0;

    public bool LeilaoEstado { get; set; } = false;

    public int LeilaoLoteFk { get; set; } = new();

    public LoteDTO Lote { get; set; } = new();

    public FotoDTO Foto  { get; set; } = new();
}
