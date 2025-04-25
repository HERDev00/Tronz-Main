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
        if(leilao.LeilaoId > 0) 
        { 
            var l = await _repository.VisualizarLeilao(new LeilaoModel(){ Id = leilao.LeilaoId});
            if (l is null) return null;

            return new LeilaoDTO()
            {
                LeilaoId = l.Id,
                LeilaoLanceactual = l.Lanceactual,
                LeilaoEstado = l.Estado,
            };
        };
        if(leilao. LeilaoLoteFk> 0) 
        { 
            var l = await _repository.VisualizarLeilao(new LeilaoModel(){ LoteFk = leilao.LeilaoLoteFk});
            if (l is null) return null;

            return new LeilaoDTO()
            {
                LeilaoId = l.Id,
                LeilaoLanceactual = l.Lanceactual,
                LeilaoEstado = l.Estado,
            };
        };
        return null;
    }
    

    public async Task<IEnumerable<LanceDTO>?> ListarLancesPorLeilao(int idLeilao)
    {
        if(idLeilao < 1) return null;
        
        var p = await _repository.ListarLancesPorLeilao(idLeilao);
        if (p == null) return null;
        
        IEnumerable<LanceDTO> Response = p.Select(c => new LanceDTO()
        {
            LanceId = c.Id,
            LanceValor = c.Valor,
            LanceData = c.Data,
            Leilao = new LeilaoDTO()
            {
                LeilaoId = c.LeilaoFk
            },
            Cliente = new ClienteDTO()
            {
                ClienteId = c.ClienteFk
            }

        });

        return Response;

    }
}
