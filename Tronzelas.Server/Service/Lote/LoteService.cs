using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Lote;

namespace Tronzelas.Server.Service.Lote;

public class LoteService (ILoteRepository repository) : ILoteService
{
    private readonly ILoteRepository _repository = repository;

    public async Task<IEnumerable<LoteDTO>> ListarLotes()
    {
        var requisicao = await _repository.ListarLotes();
        return requisicao.Select(x => new LoteDTO
        {
           LoteId = x.Lote.Id,
           LoteCor = x.Lote.Cor,
           LoteEstadodoveiculo = x.Lote.Estadodoveiculo,
           LoteFabricante = x.Lote.Fabricante,
           LoteModelo = x.Lote.Modelo,
           LoteMudancas = x.Lote.Mudancas,
           LoteNotas = x.Lote.Notas,
           LoteNumerodocarro = x.Lote.Numerodocarro,
           LoteTipodecarro = x.Lote.Tipodecarro,
           LoteTipodemotor = x.Lote.Tipodemotor,
           LoteCatalogoFk = x.Lote.CatalogoFk,
           LoteVendedorFk = x.Lote.VendedorFk,
           Fotos = x.Fotos.Select(x => new FotoDTO
           {
                FotoId = x.Id,
                FotoPath = x.Path,
                FotoLoteFk = x.LoteFk,
           })
        });
    }

    public async Task<LoteDTO?> BuscarLote(int id)
    {
        if (id < 1) return null;
        var l = await _repository.BuscarLote(new LoteModel { Id = id });
        if (l is null) return null;
        return new LoteDTO()
        {
            LoteId = l.Lote.Id,
            LoteTipodecarro = l.Lote.Tipodecarro,
            LoteModelo = l.Lote.Modelo,
            LoteFabricante = l.Lote.Fabricante,
            LoteNumerodocarro = l.Lote.Numerodocarro,
            LoteMudancas = l.Lote.Mudancas,
            LoteTipodemotor = l.Lote.Tipodemotor,
            LoteCor = l.Lote.Cor,
            LoteNotas = l.Lote.Notas,
            LoteEstadodoveiculo = l.Lote.Estadodoveiculo,
            Fotos = l.Fotos.Select(x=> new FotoDTO 
            {
                FotoId = x.Id,
                FotoPath = x.Path,
                FotoLoteFk = x.LoteFk
            })
        };
    }
}
