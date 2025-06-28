using System;

namespace Tronzelas.Client.DTO;

public class RedefinicaoSenhaDTO
{
    public int RedefinicaoId { get; set; }
    public int RedefinicaoClienteFk { get; set; } 
    public string RedefinicaoCodigoHash { get; set; } = string.Empty; 
    public DateTime RedefinicaoCriadoEm { get; set; } 
    public DateTime RedefinicaoExpiraEm { get; set; } 
    public int RedefinicaoTentativas { get; set; } 
    public bool RedefinicaoFoiUsado { get; set; } 

}
