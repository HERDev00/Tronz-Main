using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Pagamento;

public interface IPagamentoRepository
{
    Task <string> GuardarComprovativo(PagamentoModel pagamento);
    Task<IEnumerable<PagamentoModel>> ListarComprovativos();
    Task<PagamentoModel?> BuscarComprovativo(PagamentoModel pagamento);
    Task <string?> EliminarComprovativo(PagamentoModel pagamento);
}
