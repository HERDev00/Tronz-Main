using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Cliente;

public interface IClienteRepository
{
    
    Task <string> CriarConta(ClienteModel cliente);
    Task <string> LogarConta(ClienteModel cliente);
    Task<IEnumerable<ClienteModel>> ListarClientes();
    Task<ClienteModel?> BuscarCliente(ClienteModel cliente);
    Task <string> EditarPerfil(ClienteModel cliente);
    Task <string?> EliminarConta(ClienteModel cliente);
    Task<IEnumerable<LoteModel>> ListarLotePorVendedor(int vendedorFk);
}
