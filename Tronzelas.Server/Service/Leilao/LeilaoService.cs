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
            LeilaoId = x.Leilao.Id,
            // LeilaoLanceinicial = x.Lanceinicial,
            LeilaoLanceactual = x.Leilao.Lanceactual,
            LeilaoEstado = x.Leilao.Estado,
            Lote = new LoteDTO()
            {
                LoteId = x.Lote.Id,
                LoteMarca = x.Lote.Marca,
                LoteModelo = x.Lote.Modelo,
                LotePrecobase = x.Lote.PrecoBase,
                LoteStatus = x.Lote.Status,
            },

            Foto = new FotoDTO()
            {
                FotoId = x.Foto.Id,
                FotoLoteFk = x.Foto.LoteFk,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Id}/{x.Foto.Path}",
        
            }
            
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
