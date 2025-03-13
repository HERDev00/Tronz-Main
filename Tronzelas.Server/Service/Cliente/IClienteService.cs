using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Cliente;

public interface IClienteService
{
    Task <string> CriarConta(ClienteDTO cliente);
    Task <string> FotobiFront(ClienteDTO cliente);
    Task <string> FotobiBack(ClienteDTO cliente);
    Task <string> FotoRosto(ClienteDTO cliente);
    Task <string> LogarConta(ClienteDTO cliente);
    Task<IEnumerable<ClienteDTO>> ListarClientes();
    Task <string> EditarPerfil(ClienteDTO cliente);
    Task <string?> EliminarConta(int id);
        

}
