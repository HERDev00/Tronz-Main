using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Foto;

public interface IFotoService
{
    Task<string> CarregarImagem(FotoDTO foto);
    Task<IEnumerable<FotoDTO>> ListarImagens(int LoteFk);
    Task<string> EliminarImagem(FotoDTO foto);
 
}
