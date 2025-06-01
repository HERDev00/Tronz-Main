using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lance;

public interface ILanceService
{
    Task<IEnumerable<LanceDTO>?> ListarLances();
    Task<IEnumerable<LanceDTO>?> ListarLancesLeilao(int id);
    Task<IEnumerable<LanceDTO>?> ListarLancesCliente(int id);
    Task<string> FazerLance(LanceDTO lance);
   
}
