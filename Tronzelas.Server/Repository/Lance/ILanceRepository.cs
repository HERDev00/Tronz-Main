using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public interface ILanceRepository
{
    Task<IEnumerable<LanceModelResponse>> ListarLances();
    Task<LanceModelResponse?> BuscarLance(LanceModel lance);
    Task<string> FazerLance(LanceModel lance);
}
