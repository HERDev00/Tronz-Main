using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class PagamentoDTO
{
public int PagamentoId { get; set;}
public IFormFile PagamentoComprovativoFile { get; set; } = null!;
public string PagamentoComprovativo { get; set; } = string.Empty;
public int PagamentoFkcliente {get; set; }
public int PagamentoFkleilao {get; set; }
}
