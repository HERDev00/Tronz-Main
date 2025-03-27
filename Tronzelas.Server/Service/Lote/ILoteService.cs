using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lote;

public interface ILoteService
{
    Task<IEnumerable<LoteDTO>> ListarLotes();
    Task<LoteDTO?> BuscarLote(LoteDTO lote);
    Task<IEnumerable<LoteModelResponse>> ListarLotesPorVendedor(int vendedorFk);
}
