using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class CatalogoDTO
{
    public  int CatalogoId { get; set; }
    public string CatalogoTitulo { get; set;} = string.Empty; 
    public string CatalogoImagem { get; set; } = string.Empty;
    public DateTime CatalogoData { get; set; }
    public string CatalogoDescricao { get; set; } = string.Empty;
    public string CatalogoStatus { get; set; } = "desativado";
    public IFormFile Imagem { get; set; } = null!;
}
