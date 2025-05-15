using System;

namespace Tronzelas.Client.DTO;

public class FuncionarioDTO
{
    public int FuncionarioId { get; set; }

    public string FuncionarioNome { get; set; } = string.Empty;

    public string FuncionarioEmail { get; set; } = string.Empty;

    public string FuncionarioTelefone { get; set; } = string.Empty;

    public string FuncionarioAvatar { get; set; } = string.Empty;

    public string FuncionarioSenha { get; set; } = string.Empty;
    public bool FuncionarioAdmin { get; set; }
    
}
