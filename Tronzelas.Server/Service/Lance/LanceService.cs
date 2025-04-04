using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Lance;

namespace Tronzelas.Server.Service.Lance;

public class LanceService (ILanceRepository repository): ILanceService
{
    private readonly ILanceRepository _repository = repository;

    public async Task<string> FazerLance(LanceDTO lance)
    {
        if (lance == null) return "Informe os dados do lance";
        if(lance.LanceValor < 1) return "Informe o valor deste lance";
        if(lance.LanceData == DateTime.MinValue) return "Informe a data deste lance";
        if(lance.Leilao.LeilaoId < 1) return "Informe o leilão deste lance";
        if(lance.Cliente.ClienteId < 1) return "Informe o cliente deste lance";
        
        var lan = await _repository.BuscarLance(new LanceModel(){ Id = lance.LanceId});
        if(lan != null) return "Erro: Lance já cadastrado";
        
        return await _repository.FazerLance(new LanceModel()
        {
            Id = lance.LanceId,
            Valor = lance.LanceValor,
            Data = lance.LanceData,
            LeilaoFk = lance.Leilao.LeilaoId,
            ClienteFk = lance.Cliente.ClienteId,
        }); 
    }

    public async Task<IEnumerable<LanceDTO>?> ListarLances(int idLeilao)
    {
        if(idLeilao < 1) return null;
        
        var p = await _repository.ListarLances(idLeilao);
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

    public async Task<IEnumerable<LanceDTO>?> ListarLancesPorCliente(int idCliente)
    {
        if(idCliente < 1) return null;
        
        var p = await _repository.ListarLances(idCliente);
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
