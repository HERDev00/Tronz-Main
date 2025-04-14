using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Repository.Cliente;
using Tronzelas.Server.Service.Sms;

namespace Tronzelas.Server.Service.Cliente;

public class ClienteService: IClienteService
{
<<<<<<< HEAD
    private readonly string Storage = "C:/StorageTronzelas";
=======
    private readonly string Storage = URL.Server.Storage;
>>>>>>> 37c875b27b88db21460f33522352d14c99b17232
    private readonly IClienteRepository _repository;
    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

     public async Task<ClienteDTO?> BuscarCliente(ClienteDTO cliente)
    {
        var client = await _repository.BuscarCliente(new ClienteModel() { Id = cliente.ClienteId, 
        Email = cliente.ClienteEmail, Nome = cliente.ClienteNome, BI = cliente.ClienteBI });
        if (client is null) return null;
        var response = new ClienteDTO()
        {
            ClienteId = client.Id, 
            ClienteNome = client.Nome,
            ClienteEmail = client.Email,
            ClienteTelefone = client.Telefone,
            ClienteAvatar = $"{URL.Server.URL}/cliente/{client.Avatar}",
            ClienteSenha = client.Senha,
            ClienteBI = client.BI,
            ClientePais = client.Pais,
            ClienteImgbiback = client.Imgbiback,
            ClienteImgbifront = client.Imgbifront,
            ClienteImgrosto = client.Imgrosto,
            ClienteEstadoconta = client.Estadoconta
        };
        return response;
        
    }
    public async Task<string> CriarConta(ClienteCadastrarDTO cliente)
    {

        if (cliente is null) return "Erro: Digite o dados do usuario.";
        if (string.IsNullOrEmpty(cliente.ClienteNome)) return "Nome é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteEmail)) return "Email é obrigatório.";   
        if (string.IsNullOrEmpty(cliente.ClienteTelefone)) return "Telefone é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteAvatar)) return "Avatar é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return "Senha é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteBI)) return "BI é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClientePais)) return "País é obrigatório.";
        if(cliente.Imgbiback is null) return "A imagem traseira do seu Bi é obrigatória!";
        if(cliente.Imgbifront is null) return "A imagem frontal do seu Bi é obrigatória!";
        if(cliente.Imgrosto is null) return "A imagem do seu rosto é obrigatória!";

        var client = await _repository.BuscarCliente(new ClienteModel() { Email = cliente.ClienteEmail });
        if (client != null) return "Erro: Email já cadastrado.";
        

        var c = new ClienteModel
        {
            Id = cliente.ClienteId,
            Nome = cliente.ClienteNome,
            Telefone = cliente.ClienteTelefone,
            Email = cliente.ClienteEmail,
            Avatar = cliente.ClienteAvatar,
            Senha = cliente.ClienteSenha,
            BI = cliente.ClienteBI,
            Imgbiback = cliente.Imgbiback.FileName,
            Imgbifront = cliente.Imgbifront.FileName,
            Imgrosto = cliente.Imgrosto.FileName,
            Pais = cliente.ClientePais,      
        };

        

        var response = await _repository.CriarConta(c);

        if (response.Contains("Sucesso"))
        {
            string fullpath = Path.Combine(Storage, "cliente", c.Nome);

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }

            IEnumerable<IFormFile>? Files = new List<IFormFile> { cliente.Imgbiback, cliente.Imgbifront, cliente.Imgrosto };
            foreach (var item in Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
            }
            
        }
        return response;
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
        

        var c = await _repository.BuscarCliente(new ClienteModel() { Id = cliente.ClienteId });
        if (c is null) return "Erro: Cliente não encontrado.";

        c.Nome = cliente.ClienteNome;
        c.Telefone = cliente.ClienteTelefone;
        c.Email = cliente.ClienteEmail;
        c.Avatar = cliente.ClienteAvatar;
        c.Senha = cliente.ClienteSenha;
        c.BI = cliente.ClienteBI;
        c.Pais = cliente.ClientePais;
        //Tem necessidade de editar as fotos do bi, front back?
        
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

   
}