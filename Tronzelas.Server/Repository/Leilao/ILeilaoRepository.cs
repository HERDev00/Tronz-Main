using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Leilao;

public interface ILeilaoRepository
{
    Task<IEnumerable<LeilaoModelResponse>> ListarLeiloes();
    Task<LeilaoModel?> VisualizarLeilao(LeilaoModel leilao);

}
