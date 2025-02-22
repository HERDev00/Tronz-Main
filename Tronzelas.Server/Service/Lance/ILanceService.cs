using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lance;

public interface ILanceService
{
    Task<IEnumerable<LanceDTO>?> ListarLances(LanceDTO lance);
    Task<string> FazerLance(LanceDTO lance);
   
}
