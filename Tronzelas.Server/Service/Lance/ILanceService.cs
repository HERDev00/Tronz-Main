using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Lance;

public interface ILanceService
{
    Task<IEnumerable<LanceDTO>> ListarLances(int idCliente);
    Task<string> FazerLance(LanceDTO lance);
    Task<string> AjustarLance(LanceDTO lance);
    Task<string> ExcluirLance(int id);
}
