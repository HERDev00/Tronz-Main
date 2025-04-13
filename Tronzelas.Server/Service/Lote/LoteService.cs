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
           LoteMarca = x.Lote.Marca,
           LoteCor = x.Lote.Cor,
           LoteEstadodoveiculo = x.Lote.Estadodoveiculo,
           LoteFabricante = x.Lote.Fabricante,
           LoteModelo = x.Lote.Modelo,
           LoteMudancas = x.Lote.Mudancas,
           LotePrecobase = x.Lote.PrecoBase,
           LoteNotas = x.Lote.Notas,
           LoteMatricula = x.Lote.Matricula,
           LoteTipodecarro = x.Lote.Tipodecarro,
           LoteTipodemotor = x.Lote.Tipodemotor,
           LoteCatalogoFk = x.Lote.CatalogoFk,
           LoteVendedorFk = x.Lote.VendedorFk,
           Fotos = x.Fotos.Select(f => new FotoDTO
           {
                FotoId = f.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Matricula}/{f.Path}",
                FotoLoteFk = f.LoteFk,
           })
        });
    }
public async Task<LoteDTO?> BuscarLote(LoteDTO lote)
    {
        if (lote is null) return null;
        if (lote.LoteId < 1) return null;
       // if(string.IsNullOrEmpty(lote.LoteModelo)) return null;
        // if(string.IsNullOrEmpty(lote.LoteMatricula)) return null;
        
        var l = await _repository.BuscarLote(new LoteModel { Id = lote.LoteId, Modelo = lote.LoteModelo, 
        Matricula = lote.LoteMatricula });
        if (l is null) return null;
        
        return new LoteDTO()
        {
            LoteId = l.Lote.Id,
            LoteMarca = l.Lote.Marca,
            LoteTipodecarro = l.Lote.Tipodecarro,
            LoteModelo = l.Lote.Modelo,
            LoteFabricante = l.Lote.Fabricante,
            LoteMatricula = l.Lote.Matricula,
            LoteMudancas = l.Lote.Mudancas,
            LotePrecobase = l.Lote.PrecoBase,
            LoteTipodemotor = l.Lote.Tipodemotor,
            LoteCor = l.Lote.Cor,
            LoteNotas = l.Lote.Notas,
            LoteEstadodoveiculo = l.Lote.Estadodoveiculo,
            Fotos = l.Fotos.Select(x=> new FotoDTO 
            {
                FotoId = x.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{l.Lote.Matricula}/{x.Path}",
                FotoLoteFk = x.LoteFk
            })
        };
    }

    public async Task<IEnumerable<LoteDTO>> BuscarLotes(string lote)
    {
        if (lote is null) return null;
        
        var l = await _repository.BuscarLotes(lote);
        if (l is null) return null;
        
        return l.Select(x => new LoteDTO
        {
            LoteId = x.Lote.Id,
            LoteMarca = x.Lote.Marca,
            LoteTipodecarro = x.Lote.Tipodecarro,
            LoteModelo = x.Lote.Modelo,
            LoteFabricante = x.Lote.Fabricante,
            LoteMatricula = x.Lote.Matricula,
            LoteMudancas = x.Lote.Mudancas,
            LotePrecobase = x.Lote.PrecoBase,
            LoteTipodemotor = x.Lote.Tipodemotor,
            LoteCor = x.Lote.Cor,
            LoteNotas = x.Lote.Notas,
            LoteEstadodoveiculo = x.Lote.Estadodoveiculo,
            Fotos = x.Fotos.Select(f=> new FotoDTO 
            {
                FotoId = f.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Matricula}/{f.Path}",
                FotoLoteFk = f.LoteFk
            })
        });
    }

    public async Task<IEnumerable<LoteDTO>> ListarLotesPorVendedor(int vendedorFk)
    {
        var requisicao = await _repository.ListarLotesPorVendedor(vendedorFk);
        return requisicao.Select(x => new LoteDTO
        {
           LoteId = x.Lote.Id,
           LoteMarca = x.Lote.Marca,
           LoteCor = x.Lote.Cor,
           LoteEstadodoveiculo = x.Lote.Estadodoveiculo,
           LoteFabricante = x.Lote.Fabricante,
           LoteModelo = x.Lote.Modelo,
           LoteMudancas = x.Lote.Mudancas,
           LotePrecobase = x.Lote.PrecoBase,
           LoteNotas = x.Lote.Notas,
           LoteMatricula = x.Lote.Matricula,
           LoteTipodecarro = x.Lote.Tipodecarro,
           LoteTipodemotor = x.Lote.Tipodemotor,
           LoteCatalogoFk = x.Lote.CatalogoFk,
           LoteVendedorFk = x.Lote.VendedorFk,
           Fotos = x.Fotos.Select(f => new FotoDTO
           {
                FotoId = f.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Matricula}/{f.Path}",
                FotoLoteFk = f.LoteFk,
           })
        });
    }

     public async Task<IEnumerable<LoteDTO>> ListarLotesPorCatalogo(int catalogoFk)
    {
        var requisicao = await _repository.ListarLotesPorCatalogo(catalogoFk);
        return requisicao.Select(x => new LoteDTO
        {
           LoteId = x.Lote.Id,
           LoteMarca = x.Lote.Marca,
           LoteCor = x.Lote.Cor,
           LoteEstadodoveiculo = x.Lote.Estadodoveiculo,
           LoteFabricante = x.Lote.Fabricante,
           LoteModelo = x.Lote.Modelo,
           LoteMudancas = x.Lote.Mudancas,
           LotePrecobase = x.Lote.PrecoBase,
           LoteNotas = x.Lote.Notas,
           LoteMatricula = x.Lote.Matricula,
           LoteTipodecarro = x.Lote.Tipodecarro,
           LoteTipodemotor = x.Lote.Tipodemotor,
           LoteCatalogoFk = x.Lote.CatalogoFk,
           LoteVendedorFk = x.Lote.VendedorFk,
           Fotos = x.Fotos.Select(f => new FotoDTO
           {
                FotoId = f.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Matricula}/{f.Path}",
                FotoLoteFk = f.LoteFk,
           })
        });
    }
}
