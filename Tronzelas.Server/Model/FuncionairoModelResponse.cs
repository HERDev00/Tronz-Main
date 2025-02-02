using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Model;

public class FuncionairoModelResponse
{
    public TrabalhadorDTO Trabalhador { get; set; } = new();
    public IFormFile Files { get; set; }  = new[];
}
