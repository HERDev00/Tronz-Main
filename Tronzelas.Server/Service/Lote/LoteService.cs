using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Lote;

namespace Tronzelas.Server.Service.Lote;

public class LoteService (ILoteRepository repository) : ILoteService
{
    private readonly ILoteRepository _repository = repository;

     public async Task<string> SubmeterLote(StoqueResponseDTO lote)
    {
        if(lote is null) return "Erro: Informe os dados do lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteModelo)) return "Erro: Informe o modelo do veiculo no lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteTipodecarro)) return"Erro: Informe o tipo de carro do lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteFabricante)) return "Erro: Informe o fabricante do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteMatricula)) return "Erro: Informe o número do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteTipodemotor)) return "Erro: Informe o tipo de motor do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteCor)) return "Erro: Informe a cor do veiculo";
        if(string.IsNullOrEmpty(lote.Loteres.LoteNotas)) return "Erro: Descreva as condições do veiculo";
        if(string.IsNullOrEmpty(lote.Loteres.LoteEstadodoveiculo)) return "Erro: Informe se o veiculo está em leilão ou se já foi leiloado";
        if(lote.Files is null) return "Erro: Selecione as fotos do veiculo";
        //if(lote.Loteres.LoteCatalogoFk < 1) return "Erro: Informe o catalogo do veiculo";
        //if(lote.Loteres.LoteVendedorFk < 1) return "Erro: Informe o vendedor do veiculo";
        
        var Lote = await _repository.BuscarLote(new LoteModel { Id = lote.Loteres.LoteId, Matricula = lote.Loteres.LoteMatricula });
        if(Lote is not null) return "Erro: Este lote já foi cadastrado";

        var l = new LoteModelResponse
        {
            Lote = new LoteModel
            {
                Marca = lote.Loteres.LoteMarca,
                Tipodecarro = lote.Loteres.LoteTipodecarro,
                Modelo = lote.Loteres.LoteModelo,
                Fabricante = lote.Loteres.LoteFabricante,
                Matricula = lote.Loteres.LoteMatricula,
                Mudancas = lote.Loteres.LoteMudancas,
                PrecoBase = lote.Loteres.LotePrecobase,
                Tipodemotor = lote.Loteres.LoteTipodemotor,
                Cor = lote.Loteres.LoteCor,
                Notas = lote.Loteres.LoteNotas,
                Estadodoveiculo = lote.Loteres.LoteEstadodoveiculo,
                CatalogoFk = lote.Loteres.LoteCatalogoFk,
                VendedorFk = lote.Loteres.LoteVendedorFk,
                Status = lote.Loteres.LoteStatus, // Lote inicialmente não está disponível para leilão
            },

            Fotos = lote.Files.Select(x => new FotoModel
            {
                Path = x.FileName,
            })

        };
        var response = await _repository.SubmeterLote(l);

         if (response.Contains("sucesso"))
         {
            string fullpath = Path.Combine(URL.Server.Storage, "Lotes", l.Lote.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }

            foreach (var item in lote.Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
            }

         }
        return response;

    }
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
            LoteStatus = x.Lote.Status,
            Fotos = x.Fotos.Select(f => new FotoDTO
            {
                FotoId = f.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{x.Lote.Id}/{f.Path}",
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
            LoteCatalogoFk = l.Lote.CatalogoFk,
            LoteVendedorFk = l.Lote.VendedorFk,
            LoteEstadodoveiculo = l.Lote.Estadodoveiculo,
            LoteStatus = l.Lote.Status,
            Fotos = l.Fotos.Select(x=> new FotoDTO
            {
                FotoId = x.Id,
                FotoPath = $"{URL.Server.URL}/Lotes/{l.Lote.Id}/{x.Path}",
                FotoLoteFk = x.LoteFk
            })
        };
    }

   
}
