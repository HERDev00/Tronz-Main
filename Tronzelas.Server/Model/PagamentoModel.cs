using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tronzelas.Server.Model;

public class PagamentoModel
{
    [Column("id")]
    public int Id { get; set; }

    [Column("comprovativo")]
    public string Comprovativo { get; set; } = string.Empty;

    [Column("idcliente")]
    public int Fkcliente { get; set; }

    [Column("idleilao")]
    public int Fkleilao { get; set; }
}
