using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lote;

public interface ILoteRepository
{
    Task<IEnumerable<LoteModelResponse>> ListarLotes();
    Task<IEnumerable<LoteModelResponse>?> BuscarLotes(string lote);
    Task<LoteModelResponse?> BuscarLote(LoteModel lote);
    Task<IEnumerable<LoteModelResponse>> ListarLotesPorVendedor(int vendedorFk);
    Task<IEnumerable<LoteModelResponse>> ListarLotesPorCatalogo(int catalogoFk);

}
