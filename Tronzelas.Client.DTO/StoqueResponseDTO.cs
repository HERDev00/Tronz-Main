using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class StoqueResponseDTO
{
    public LoteDTOResponse Loteres { get; set; } = new();
    public IEnumerable<IFormFile>? Files { get; set; } = [];

}
