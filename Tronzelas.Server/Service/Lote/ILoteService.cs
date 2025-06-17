using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lote;

public interface ILoteService
{
    Task<string> SubmeterLote(StoqueResponseDTO lote);
    Task<IEnumerable<LoteDTO>> ListarLotes();
    Task<LoteDTO?> BuscarLote(LoteDTO lote);

}
