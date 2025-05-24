using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Leilao;

namespace Tronzelas.Server.Service.Leilao;

public class LeilaoService(ILeilaoRepository repository): ILeilaoService
{
    private readonly ILeilaoRepository _repository = repository;
   
    public async Task<IEnumerable<LeilaoDTO>?> ListarLeiloes(int loteid)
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
        if(leilao.LeilaoId > 0) 
        { 
            var l = await _repository.VisualizarLeilao(new LeilaoModel(){ Id = leilao.LeilaoId});
            if (l is null) return null;

            return new LeilaoDTO()
            {
                LeilaoId = l.Id,
                LeilaoLanceactual = l.Lanceactual,
                LeilaoLoteFk = l.LoteFk,
                LeilaoEstado = l.Estado,
            };
        };
        if(leilao.LeilaoLoteFk > 0) 
        { 
            var l = await _repository.VisualizarLeilao(new LeilaoModel(){ LoteFk = leilao.LeilaoLoteFk});
            if (l is null) return null;

            return new LeilaoDTO()
            {
                LeilaoId = l.Id,
                LeilaoLanceactual = l.Lanceactual,
                LeilaoLoteFk = l.LoteFk,
                LeilaoEstado = l.Estado,
            };
        };
        return null;
    }
    
}
