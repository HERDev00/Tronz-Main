using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public interface ILanceRepository
{
    Task<IEnumerable<LanceModel>> ListarLances(LanceModel lance);
    Task<LanceModel?> BuscarLance(LanceModel lance);
    Task<string> FazerLance(LanceModel lance);
}
