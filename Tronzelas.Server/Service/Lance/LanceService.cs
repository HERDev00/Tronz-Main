using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Lance;

namespace Tronzelas.Server.Service.Lance;

public class LanceService(ILanceRepository repository) : ILanceService
{
    private readonly ILanceRepository _repository = repository;

    public async Task<string> FazerLance(LanceDTO lance)
    {
        if (lance == null) return "Informe os dados do lance";
        if (lance.LanceValor < 1) return "Informe o valor deste lance";
        if (lance.LanceData == DateTime.MinValue) return "Informe a data deste lance";
        if (lance.Leilao.LeilaoId < 1) return "Informe o leilão deste lance";
        if (lance.Cliente.ClienteId < 1) return "Informe o cliente deste lance";

        var lan = await _repository.BuscarLance(new LanceModel() { Id = lance.LanceId });
        if (lan != null) return "Erro: Lance já cadastrado";

        return await _repository.FazerLance(new LanceModel()
        {
            Id = lance.LanceId,
            Valor = lance.LanceValor,
            Data = lance.LanceData,
            LeilaoFk = lance.Leilao.LeilaoId,
            ClienteFk = lance.Cliente.ClienteId,
        });
    }


    public async Task<IEnumerable<LanceDTO>?> ListarLances()
    {

        var p = await _repository.ListarLances();
        if (p == null) return null;

        IEnumerable<LanceDTO> Response = p.Select(c => new LanceDTO()
        {
            LanceId = c.Lance.Id,
            LanceValor = c.Lance.Valor,
            LanceData = c.Lance.Data,
            Leilao = new LeilaoDTO()
            {
                LeilaoId = c.Leilao.Id,
                LeilaoLanceactual = c.Leilao.Lanceactual,
                LeilaoLoteFk = c.Leilao.LoteFk,
            },
            Cliente = new ClienteDTO()
            {
                ClienteId = c.Cliente.Id,
                ClienteNome = c.Cliente.Nome,
                ClienteAvatar = $"{URL.Server.URL}/Usuario/{c.Cliente.Id}/{c.Cliente.Avatar}",
                ClienteEmail = c.Cliente.Email,
            }

        });

        return Response;

    }
    public async Task<IEnumerable<LanceDTO>?> ListarLancesLeilao(int id)
    {

        var p = await _repository.ListarLancesLeilao(id);
        if (p == null) return null;

        IEnumerable<LanceDTO> Response = p.Select(c => new LanceDTO()
        {
            LanceId = c.Lance.Id,
            LanceValor = c.Lance.Valor,
            LanceData = c.Lance.Data,
            Leilao = new LeilaoDTO()
            {
                LeilaoId = c.Leilao.Id,
                LeilaoLanceactual = c.Leilao.Lanceactual,
                LeilaoLoteFk = c.Leilao.LoteFk,
            },
            Cliente = new ClienteDTO()
            {
                ClienteId = c.Cliente.Id,
                ClienteNome = c.Cliente.Nome,
                ClienteAvatar = $"{URL.Server.URL}/Usuario/{c.Cliente.Id}/{c.Cliente.Avatar}",
                ClienteEmail = c.Cliente.Email,
            }

        });

        return Response;

    }
     public async Task<IEnumerable<LanceDTO>?> ListarLancesCliente(int id)
    {

        var p = await _repository.ListarLancesCliente(id);
        if (p == null) return null;

        IEnumerable<LanceDTO> Response = p.Select(c => new LanceDTO()
        {
            LanceId = c.Lance.Id,
            LanceValor = c.Lance.Valor,
            LanceData = c.Lance.Data,
            Leilao = new LeilaoDTO()
            {
                LeilaoId = c.Leilao.Id,
                LeilaoLanceactual = c.Leilao.Lanceactual,
                LeilaoLoteFk = c.Leilao.LoteFk,
            },
            Cliente = new ClienteDTO()
            {
                ClienteId = c.Cliente.Id,
                ClienteNome = c.Cliente.Nome,
                ClienteAvatar = $"{URL.Server.URL}/Usuario/{c.Cliente.Id}/{c.Cliente.Avatar}",
                ClienteEmail = c.Cliente.Email,
            }

        });

        return Response;

    }

}
