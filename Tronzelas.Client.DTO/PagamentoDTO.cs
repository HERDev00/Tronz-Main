using System;

namespace Tronzelas.Client.DTO;

public class PagamentoDTO
{
public int PagamentoId { get; set;}
public string PagamentoComprovativo { get; set; } = string.Empty;
public int Pagamentofkcliente {get; set; }
public int Pagamentofkleilao {get; set; }
}
