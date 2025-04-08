using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Pagamento;

public interface IPagamentoService
{
    Task <string> GuardarComprovativo(PagamentoDTO pagamento);
    Task<IEnumerable<PagamentoDTO>> ListarComprovativos();
    Task<PagamentoDTO?> BuscarComprovativo(PagamentoDTO pagamento);
    Task <string?> EliminarComprovativo(PagamentoDTO pagamento);
}
