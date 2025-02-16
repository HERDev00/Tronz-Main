using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Leilao;

namespace Tronzelas.Server.Service.Leilao;

public class LeilaoService(ILeilaoRepository repository): ILeilaoService
{
    private readonly ILeilaoRepository _repository = repository;
   
    public async Task<IEnumerable<LeilaoDTO>?> ListarLeiloes()
    {
         var lista = await _repository.ListarLeiloes();
        
        IEnumerable<LeilaoDTO> response = lista.Select(x=> new LeilaoDTO()
        {
            LeilaoId = x.Id,
            LeilaoLanceinicial = x.Lanceinicial,
            LeilaoLanceactual = x.Lanceactual,
            LeilaoEstado = x.Estado,
        }); 
        return response; 
    }

    public async Task<LeilaoDTO?> VisualizarLeilao(int id)
    {
        var l = await _repository.VisualizarLeilao(new LeilaoModel { Id = id });

        if (l is null) return null;

        return new LeilaoDTO()
        {
            LeilaoId = l.Id,
            LeilaoLanceinicial = l.Lanceinicial,
            LeilaoLanceactual = l.Lanceactual,
            LeilaoEstado = l.Estado,
        };
    }
}
