using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Cliente;

public interface IClienteService
{
    Task <string> CriarConta(ClienteCadastrarDTO cliente);
    Task <ClienteDTO?> LogarConta(ClienteDTO cliente);
    Task <ClienteDTO?> BuscarCliente(int id);
    Task<IEnumerable<ClienteDTO>> ListarClientes();
    Task <string> EditarPerfil(ClienteCadastrarDTO cliente);
    Task <string?> EliminarConta(int id);
    
        

}
