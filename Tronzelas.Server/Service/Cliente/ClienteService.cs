using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Cliente;

namespace Tronzelas.Server.Service.Cliente;

public class ClienteService: IClienteService
{
    private readonly IClienteRepository _repository;
    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> CriarConta(ClienteDTO cliente)
    {
        var p = new ClienteModel()
        {
            Id = cliente.ClienteId,
            Nome = cliente.ClienteNome,
            Telefone = cliente.ClienteTelefone,
            Email = cliente.ClienteEmail,
            Avatar = cliente.ClienteAvatar,
            Senha = cliente.ClienteSenha,
            BI = cliente.ClienteBI,
            Pais = cliente.ClientePais,
            Cidade = cliente.ClienteCidade,
            Morada = cliente.ClienteMorada


        };
        return await _repository.CriarConta(p);
    }

    public async Task<string> EditarPerfil(ClienteDTO cliente)
    {
        var p = new ClienteModel()
        {
            Id = cliente.ClienteId,
            Nome = cliente.ClienteNome,
            Telefone = cliente.ClienteTelefone,
            Email = cliente.ClienteEmail,
            Avatar = cliente.ClienteAvatar,
            Senha = cliente.ClienteSenha,
            BI = cliente.ClienteBI,
            Pais = cliente.ClientePais,
            Cidade = cliente.ClienteCidade,
            Morada = cliente.ClienteMorada


        };
        return await _repository.EditarPerfil(p);
    }

    public async Task<string?> EliminarConta(int id)
    {
        return await _repository.EliminarConta(id);
    }

    public async Task<IEnumerable<ClienteDTO>> ListarClientes()
    {
        var p = await _repository.ListarClientes();
        IEnumerable<ClienteDTO> Response = p.Select(c => new ClienteDTO()
        {
            ClienteId = c.Id,
            ClienteNome = c.Nome,
            ClienteEmail = c.Email,
            ClienteTelefone = c.Telefone,
            ClienteAvatar = c.Avatar,
            ClienteSenha = c.Senha,
            ClienteBI = c.BI,
            ClientePais = c.Pais,
            ClienteCidade = c.Cidade,
            ClienteMorada = c.Morada,
            ClienteEstadoconta = c.Estadoconta

        });

        return Response;

    }

        
        
    
}