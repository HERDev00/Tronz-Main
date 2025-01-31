using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public interface ILanceRepository
{
    Task<string> FazerLance(LanceModel lance);
    Task<string> AjustarLance(LanceModel lance);
    Task<string> ExcluirLance(int id);
}
