using System;

namespace Tronzelas.Client.DTO;

public class LanceDTO
{
    public int LanceId { get; set; }

    public double LanceValor { get; set; } = 0;

    public DateTime LanceData { get; set; } 

    public bool LanceEstado { get; set; } = true;

    public LeilaoDTO Leilao { get; set; } = new();

    public ClienteDTO Cliente { get; set; } = new();
}
