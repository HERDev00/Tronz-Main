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
        if (cliente is null) return "Erro: Digite o dados do usuario.";
        if (string.IsNullOrEmpty(cliente.ClienteNome)) return "Nome é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteEmail)) return "Email é obrigatório.";   
        if (string.IsNullOrEmpty(cliente.ClienteTelefone)) return "Telefone é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteAvatar)) return "Avatar é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return "Senha é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteBI)) return "BI é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClientePais)) return "País é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteCidade))  return "Cidade é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteMorada)) return "Morada é obrigatória.";

        var client = await _repository.BuscarCliente(new ClienteModel() { Email = cliente.ClienteEmail });
        if (client != null) return "Erro: Email já cadastrado.";
        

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

    public async Task<string> LogarConta(ClienteDTO cliente)
    {
        if (cliente is null) return "Erro: Digite o dados da conta.";
        if (string.IsNullOrEmpty(cliente.ClienteEmail)) return "Email é obrigatório.";   
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return "Senha é obrigatória.";

        var p = new ClienteModel()
        {
            Email = cliente.ClienteEmail,
            Senha = cliente.ClienteSenha,
        };
        return await _repository.LogarConta(p);
    }

    public async Task<string> EditarPerfil(ClienteDTO cliente)
    {
        if (cliente is null) return "Erro: Digite o dados do usuario.";
        if (string.IsNullOrEmpty(cliente.ClienteNome)) return "Nome é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteEmail)) return "Email é obrigatório.";   
        if (string.IsNullOrEmpty(cliente.ClienteTelefone)) return "Telefone é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteAvatar)) return "Avatar é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return "Senha é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteBI)) return "BI é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClientePais)) return "País é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteCidade))  return "Cidade é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteMorada)) return "Morada é obrigatória.";

        var c = await _repository.BuscarCliente(new ClienteModel() { Id = cliente.ClienteId });
        if (c is null) return "Erro: Cliente não encontrado.";

        c.Nome = cliente.ClienteNome;
        c.Telefone = cliente.ClienteTelefone;
        c.Email = cliente.ClienteEmail;
        c.Avatar = cliente.ClienteAvatar;
        c.Senha = cliente.ClienteSenha;
        c.BI = cliente.ClienteBI;
        c.Pais = cliente.ClientePais;
        c.Cidade = cliente.ClienteCidade;
        c.Morada = cliente.ClienteMorada;
        
        return await _repository.EditarPerfil(c);
    }

    public async Task<string?> EliminarConta(int id)
    {
        var c = await _repository.BuscarCliente(new ClienteModel() { Id = id });
        if (c is null) return "Erro: Cliente não encontrado.";
        return await _repository.EliminarConta(c);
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