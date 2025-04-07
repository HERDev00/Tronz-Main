using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Leilao;

public interface ILeilaoService
{
    Task<IEnumerable<LeilaoDTO>?> ListarLeiloes();
    Task<LeilaoDTO?> VisualizarLeilao(LeilaoDTO leilao);
    Task<IEnumerable<LanceDTO>?> ListarLancesPorLeilao(int idLeilao);
}
