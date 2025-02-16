using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Lance;

namespace Tronzelas.Server.Service.Lance;

public class LanceService (ILanceRepository repository): ILanceService
{
    private readonly ILanceRepository _repository = repository;
    public async Task<string> AjustarLance(LanceDTO lance)
    {
        if (lance == null) return "Informe os dados do lance";
        if(lance.LanceValor < 1) return "Informe o valor deste lance";
        if(lance.LanceData == DateTime.MinValue) return "Informe a data deste lance";

        var l = await _repository.BuscarLance(lance.LanceId);
        if (l == null) return "Erro: Lance não encontrado";

        l.Valor = lance.LanceValor;
        l.Data = lance.LanceData;
        return await _repository.AjustarLance(l);
    }

    public async Task<string> ExcluirLance(int id)
    {
        var lance = await _repository.BuscarLance(id);
        if (lance == null) return "Erro: Lance não encontrado";
        return await _repository.ExcluirLance(lance);
    }

    public async Task<string> FazerLance(LanceDTO lance)
    {
        if (lance == null) return "Informe os dados do lance";
        if(lance.LanceValor < 1) return "Informe o valor deste lance";
        if(lance.LanceData == DateTime.MinValue) return "Informe a data deste lance";
        
        return await _repository.FazerLance(new LanceModel()
        {
            Id = lance.LanceId,
            Valor = lance.LanceValor,
            Data = lance.LanceData,
            LeilaoFk = lance.Leilao.LeilaoId,
            ClienteFk = lance.Cliente.ClienteId,
        }); 
    }

    public async Task<IEnumerable<LanceDTO>> ListarLances(int idCliente)
    {
        var p = await _repository.ListarLances(idCliente);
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
