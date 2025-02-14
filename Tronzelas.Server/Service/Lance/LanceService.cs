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
        var l = new LanceModel()
        {
            Id = lance.LanceId,
            Valor = lance.LanceValor
        };
        return await _repository.AjustarLance(l);
    }

    public async Task<string> ExcluirLance(int id)
    {
        return await _repository.ExcluirLance(id);
    }

    public async Task<string> FazerLance(LanceDTO lance)
    {
       return await _repository.FazerLance(new LanceModel()
        {
            Id = lance.LanceId,
            Valor = lance.LanceValor,
            Data = lance.LanceData,
            LeilaoFk = lance.Leilao.LeilaoId,
            ClienteFk = lance.Cliente.ClienteId,
        }); 
    }
}
