using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class FotoDTO
{
    public int FotoId { get; set; }

    public string FotoPath { get; set; } = string.Empty;
    public IFormFile? FotoImagem { get; set; }
    
    public int FotoLoteFk {get; set;}

}
