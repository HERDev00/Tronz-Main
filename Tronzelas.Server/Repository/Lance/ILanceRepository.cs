using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public interface ILanceRepository
{
    Task<IEnumerable<LanceModel>> ListarLances(int idCliente);
    Task<LanceModel> BuscarLance(int id);
    Task<string> FazerLance(LanceModel lance);
    Task<string> AjustarLance(LanceModel lance);
    Task<string> ExcluirLance(LanceModel lance);
}
