using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lote;

public interface ILoteRepository
{
    Task<string> SubmeterLote (LoteModelResponse lote);
    Task<IEnumerable<LoteModelResponse>> ListarLotes();
    Task<LoteModelResponse?> BuscarLote(LoteModel lote);

}
