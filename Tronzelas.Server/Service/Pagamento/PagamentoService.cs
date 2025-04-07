using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Pagamento;

namespace Tronzelas.Server.Service.Pagamento;

public class PagamentoService (IPagamentoRepository repository) : IPagamentoService
{
    private readonly IPagamentoRepository _repository = repository;
    private readonly string Storage = URL.Server.Storage;
    public async Task<string> GuardarComprovativo(PagamentoDTO pagamento)
    {
        var pagamentoModel = new PagamentoModel
        {
            Comprovativo = pagamento.PagamentoComprovativo,
            Fkcliente = pagamento.PagamentoFkcliente,
            Fkleilao = pagamento.PagamentoFkleilao
        };
        var c = await _repository.BuscarComprovativo(pagamentoModel);
        if (c is not null) return "Erro: Comprovativo já existe.";

        var response = await _repository.GuardarComprovativo(pagamentoModel);

        if (response.Contains("Sucesso"))
        {
            string fullpath = Path.Combine(Storage, "Comprovativos", c.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }

            IFormFile formFile = pagamento.PagamentoComprovativoFile;
                string caminhoArquivo = Path.Combine(fullpath, formFile.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await formFile.CopyToAsync(stream);
            
        }
        return response;


    }
    public async Task<PagamentoDTO?> BuscarComprovativo(PagamentoDTO pagamento)
    {
        var pagamentoModel = new PagamentoModel
        {
            Id = pagamento.PagamentoId,
            Comprovativo = pagamento.PagamentoComprovativo,
            Fkcliente = pagamento.PagamentoFkcliente,
            Fkleilao = pagamento.PagamentoFkleilao
        };
        var id = await _repository.BuscarComprovativo(pagamentoModel);
        if (id is null) return null;
        return new PagamentoDTO()
        {
            PagamentoId = id.Id,
            PagamentoComprovativo = id.Comprovativo,
            PagamentoFkcliente = id.Fkcliente,
            PagamentoFkleilao = id.Fkleilao
        };
    }
       

    public async Task<string?> EliminarComprovativo(PagamentoDTO pagamento)
    {
        var pagamentoModel = new PagamentoModel
        {
            Id = pagamento.PagamentoId,
            Comprovativo = pagamento.PagamentoComprovativo,
            Fkcliente = pagamento.PagamentoFkcliente,
            Fkleilao = pagamento.PagamentoFkleilao
        };
        return await _repository.EliminarComprovativo(pagamentoModel);
    }


    public async Task<IEnumerable<PagamentoDTO>> ListarComprovativos()
    {
        var p = await _repository.ListarComprovativos();
        var response = p.Select(p => new PagamentoDTO
        {
            PagamentoId = p.Id,
            PagamentoComprovativo = p.Comprovativo,
            PagamentoFkcliente = p.Fkcliente,
            PagamentoFkleilao = p.Fkleilao
        });
        return response;
    }
}
