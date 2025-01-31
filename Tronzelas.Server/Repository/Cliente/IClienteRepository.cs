using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Cliente;

public interface IClienteRepository
{
    
    Task <string> CriarConta(ClienteModel cliente);
    Task<IEnumerable<ClienteModel>> ListarClientes();
    Task <string> EditarPerfil(ClienteModel cliente);
    Task <string?> EliminarConta(int id);
    Task<IEnumerable<LoteModel>> ListarLotePorVendedor(int vendedorFk);
}
