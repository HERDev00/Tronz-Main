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
       // if(string.IsNullOrEmpty(cliente.ClienteImgbiback)) return "A imagem traseira do seu Bi é obrigatória!";
       // if(string.IsNullOrEmpty(cliente.ClienteImgbifront)) return "A imagem frontal do seu Bi é obrigatória!";
       // if(string.IsNullOrEmpty(cliente.ClienteImgrosto)) return "A imagem do seu rosto é obrigatória!";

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
          //  Imgbiback = cliente.ClienteImgbiback,
          //  Imgbifront = cliente.ClienteImgbifront,
          // Imgrosto = cliente.ClienteImgrosto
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
        // Tem necessidade de editar as fotos do bi, front back?

        var c = await _repository.BuscarCliente(new ClienteModel() { Id = cliente.ClienteId });
        if (c is null) return "Erro: Cliente não encontrado.";

        c.Nome = cliente.ClienteNome;
        c.Telefone = cliente.ClienteTelefone;
        c.Email = cliente.ClienteEmail;
        c.Avatar = cliente.ClienteAvatar;
        c.Senha = cliente.ClienteSenha;
        c.BI = cliente.ClienteBI;
        c.Pais = cliente.ClientePais;
        // Tem necessidade de editar as fotos do bi, front back?
        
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
            ClienteImgbiback = c.Imgbiback,
            ClienteImgbifront = c.Imgbifront,
            ClienteImgrosto = c.Imgrosto,
            ClienteEstadoconta = c.Estadoconta

        });

        return Response;

    }

    public  Task<string> FotobiFront(ClienteDTO cliente)
    {
        throw new NotImplementedException();
        /*if(string.IsNullOrEmpty(cliente.ClienteImgbifront)) return "A imagem do seu bi é obrigatória";

        return null;*/
        
    }

    public Task<string> FotobiBack(ClienteDTO cliente)
    {
        throw new NotImplementedException();
    }

    public Task<string> FotoRosto(ClienteDTO cliente)
    {
        throw new NotImplementedException();
    }
}