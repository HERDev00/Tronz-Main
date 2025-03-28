using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Cliente;

public interface IClienteService
{
    Task <string> CriarConta(ClienteCadastrarDTO cliente);
    Task <string> LogarConta(ClienteDTO cliente);
    Task <ClienteDTO?> BuscarCliente(ClienteDTO cliente);
    Task<IEnumerable<ClienteDTO>> ListarClientes();
    Task <string> EditarPerfil(ClienteDTO cliente);
    Task <string?> EliminarConta(int id);
    
        

}
