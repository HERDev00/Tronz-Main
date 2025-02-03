using System;

namespace Tronzelas.Server.Service.Lote;

public interface ILoteService
{
    Task<IEnumerable<LoteDTO>> ListarLotes();
}
