using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lote;

public interface ILoteService
{
    Task<IEnumerable<LoteDTO>> ListarLotes();
    Task<LoteDTO?> BuscarLote(LoteDTO lote);
    Task<IEnumerable<LoteDTO>> BuscarLotes(string lote);
    Task<IEnumerable<LoteDTO>> ListarLotesPorVendedor(int vendedorFk);
    Task<IEnumerable<LoteDTO>> ListarLotesPorCatalogo(int catalogoFk);
}
