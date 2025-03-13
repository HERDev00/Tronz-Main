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
         if (lista is null) return null;
        
        IEnumerable<LeilaoDTO> response = lista.Select(x=> new LeilaoDTO()
        {
            LeilaoId = x.Id,
           // LeilaoLanceinicial = x.Lanceinicial,
            LeilaoLanceactual = x.Lanceactual,
            LeilaoEstado = x.Estado,
        }); 
        return response; 
    }

    public async Task<LeilaoDTO?> VisualizarLeilao(LeilaoDTO leilao)
    {
        if(leilao is null) return null;
        if(leilao.LeilaoId < 1) return null;
        if(leilao.Lote is null) return null;
        if(leilao.Lote.LoteId < 1) return null;
        
        var l = await _repository.VisualizarLeilao(new LeilaoModel(){ Id = leilao.LeilaoId, LoteFk = leilao.Lote.LoteId});
        if (l is null) return null;

        return new LeilaoDTO()
        {
            LeilaoId = l.Id,
           // LeilaoLanceinicial = l.Lanceinicial,
            LeilaoLanceactual = l.Lanceactual,
            LeilaoEstado = l.Estado,
        };
    }
}
