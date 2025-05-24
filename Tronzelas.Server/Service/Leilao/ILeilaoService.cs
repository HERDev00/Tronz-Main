using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Leilao;

public interface ILeilaoService
{
    Task<IEnumerable<LeilaoDTO>?> ListarLeiloes(int loteid);
    Task<LeilaoDTO?> VisualizarLeilao(LeilaoDTO leilao);

}
