using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tronzelas.Server.Model;
[Table("tabelaredefinicaosenha")]
public class RedefinicaoSenhaModel
{
    [Column("id")]
    public int Id { get; set; }
    [Column("idcliente")]
    public int ClienteFk { get; set; } 
    [Column("codigohash")]
    public string CodigoHash { get; set; } = string.Empty; 
    [Column("criadoem")]    
    public DateTime CriadoEm { get; set; } 
    [Column("expiraem")]
    public DateTime ExpiraEm { get; set; } 
    [Column("tentativas")]
    public int Tentativas { get; set; } 
    [Column("foiusado")]       
    public bool FoiUsado { get; set; } 
}
