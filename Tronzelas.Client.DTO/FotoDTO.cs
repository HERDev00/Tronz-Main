using System;

namespace Tronzelas.Client.DTO;

public class FotoDTO
{
    public int FotoId { get; set; }

    public string FotoPath { get; set; } = string.Empty;

    public int FotoLoteFk {get; set;}
}
