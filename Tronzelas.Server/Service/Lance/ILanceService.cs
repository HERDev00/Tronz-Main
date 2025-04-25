using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lance;

public interface ILanceService
{
    Task<IEnumerable<LanceDTO>?> ListarLances(int idLeilao);
    Task<IEnumerable<LanceDTO>?> ListarLancesPorCliente(int idCliente);
    Task<string> FazerLance(LanceDTO lance);
   
}
