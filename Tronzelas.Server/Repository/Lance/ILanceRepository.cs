using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public interface ILanceRepository
{
    Task<IEnumerable<LanceModelResponse>> ListarLances();
    Task<IEnumerable<LanceModelResponse>> ListarLancesLeilao(int id);
    Task<IEnumerable<LanceModelResponse>> ListarLancesCliente(int id);

    Task<LanceModelResponse?> BuscarLance(LanceModel lance);
    Task<string> FazerLance(LanceModel lance);
}
