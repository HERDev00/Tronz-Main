using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lote;

public interface ILoteRepository
{
    Task<IEnumerable<LoteModelResponse>> ListarLotes();
    Task<LoteModelResponse?> BuscarLote(LoteModel lote);
    Task<IEnumerable<LoteModelResponse>> ListarLotesPorVendedor(int vendedorFk);
}
