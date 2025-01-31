using System;

namespace Tronzelas.Client.DTO;

public class LeilaoDTO
{
    public int LeilaoId { get; set; }

    public double LeilaoLanceinicial { get; set; } = 0;
    
    public double LeilaoLanceactual { get; set; } = 0;

    public bool LeilaoEstado { get; set; } = false;
    
    public LoteDTO Lote { get; set; } =new();
    public List<ClienteDTO> Clientes {get; set;} = new();  
}
