using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class LoteDTO
{
    public int LoteId { get; set; }
    
    public string LoteMarca { get; set; } = string.Empty;

    public string LoteTipodecarro { get; set; } = string.Empty;

    public string LoteModelo { get; set; } = string.Empty;

    public string LoteFabricante { get; set; } = string.Empty;

    public string LoteMatricula { get; set; } = string.Empty;

    public string LoteMudancas { get; set; } = string.Empty;

    public string LoteTipodemotor { get; set; } = string.Empty;

    public string  LoteCor { get; set; } = string.Empty;

    public double LotePrecobase { get; set; }

    public string LoteNotas {get; set;} = string.Empty;

    public string  LoteEstadodoveiculo { get; set; } = string.Empty;

    public int LoteVendedorFk {get; set;}
    
    public int LoteCatalogoFk {get; set;} 
    
    public bool LoteStatus { get; set; } = false;

    public IEnumerable<FotoDTO> Fotos { get; set; } = [];

}
