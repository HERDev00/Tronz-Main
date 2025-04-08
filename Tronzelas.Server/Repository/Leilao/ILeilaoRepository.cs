using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Leilao;

public interface ILeilaoRepository
{
    Task<IEnumerable<LeilaoModel>> ListarLeiloes();
    Task<LeilaoModel?> VisualizarLeilao(LeilaoModel leilao);
    Task<IEnumerable<LanceModel>> ListarLancesPorLeilao(int idLeilao);
}
