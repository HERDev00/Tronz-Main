using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Repository.Cliente;
using Tronzelas.Server.Service.Sms;

namespace Tronzelas.Server.Service.Cliente;

public class ClienteService(IClienteRepository repository): IClienteService
{

    private readonly string Storage = URL.Server.Storage;
    private readonly IClienteRepository _repository = repository;
    

     public async Task<ClienteDTO?> BuscarCliente(string busca)
    {
        if (string.IsNullOrEmpty(busca)) return null;
        // Verifica se 'busca' é um número (Id) ou string (Email)
        ClienteModel c;
        if (int.TryParse(busca, out int num))
        {
            c = new ClienteModel() { Id = num};
        }
        else
        {
            c = new ClienteModel() { Email = busca, Telefone = busca };
        }
        var client = await _repository.BuscarCliente(c);
        if (client is null) return null;
        var response = new ClienteDTO()
        {
            ClienteId = client.Id, 
            ClienteNome = client.Nome,
            ClienteEmail = client.Email,
            ClienteTelefone = client.Telefone,
            ClienteAvatar = $"{URL.Server.URL}/Usuario/{client.Id}/{client.Avatar}",
            ClienteSenha = client.Senha,
            ClienteBI = client.BI,
            ClientePais = client.Pais,
            ClienteImgbiback = $"{URL.Server.URL}/Usuario/{client.Id}/{client.Imgbiback}",
            ClienteImgbifront = $"{URL.Server.URL}/Usuario/{client.Id}/{client.Imgbifront}",
            ClienteImgrosto = $"{URL.Server.URL}/Usuario/{client.Id}/{client.Imgrosto}",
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
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return "Senha é obrigatória.";
        if (string.IsNullOrEmpty(cliente.ClienteBI)) return "BI é obrigatório.";
        if (string.IsNullOrEmpty(cliente.ClientePais)) return "País é obrigatório.";
        if(cliente.Imgbiback is null) return "A imagem traseira do seu Bi é obrigatória!";
        if(cliente.Imgbifront is null) return "A imagem frontal do seu Bi é obrigatória!";
        if(cliente.Imgrosto is null) return "A imagem do seu rosto é obrigatória!";

        var client = await _repository.BuscarCliente(new ClienteModel() { Email = cliente.ClienteEmail });
        if (client != null) return "Erro: Email já cadastrado.";

       string senhaCriptografada = Sha3PasswordHasher.HashearSenha(cliente.ClienteSenha);

        var c = new ClienteModel
        {
            Id = cliente.ClienteId,
            Nome = cliente.ClienteNome,
            Telefone = cliente.ClienteTelefone,
            Email = cliente.ClienteEmail,
            Avatar = "avatar.jpg",
            Senha = senhaCriptografada,
            BI = cliente.ClienteBI,
            Imgbiback = cliente.Imgbiback.FileName,
            Imgbifront = cliente.Imgbifront.FileName,
            Imgrosto = cliente.Imgrosto.FileName,
            Pais = cliente.ClientePais, 
        };

        

        var response = await _repository.CriarConta(c);

        if (response.Contains("Sucesso"))
        {
            string fullpath = Path.Combine(Storage, "Usuario", c.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }

            IEnumerable<IFormFile>? Files = new List<IFormFile> {  cliente.Imgbiback, cliente.Imgbifront, cliente.Imgrosto };
            foreach (var item in Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
            }
            
        }
        return response;
    }

    public async Task<ClienteDTO?> LogarConta(ClienteDTO cliente)
    {
        if (cliente is null) return null;
        if (string.IsNullOrEmpty(cliente.ClienteEmail)) return null;   
        if (string.IsNullOrEmpty(cliente.ClienteSenha)) return null;

        var p = new ClienteModel()
        {
            Email = cliente.ClienteEmail,
            Senha = cliente.ClienteSenha,
        };
        var result = await _repository.LogarConta(p);
        if (result is not null)
        {
            var response = new ClienteDTO()
            {
                ClienteId = result.Id, 
                ClienteNome = result.Nome,
                ClienteEmail = result.Email,
                ClienteAvatar = $"{URL.Server.URL}/Usuario/{result.Nome}/{result.Avatar}",
                ClienteEstadoconta = result.Estadoconta,
            };
            return response;
        }
        return null;
    }

    public async Task<string> EditarPerfil(ClienteDTO cliente)
    {
        if (cliente is null) return "Erro: Digite o dados do usuario.";

        var c = await _repository.BuscarCliente(new ClienteModel { Id = cliente.ClienteId, Email = cliente.ClienteEmail });
        if (c is null) return "Erro: Cliente não encontrado.";
        
        if (!string.IsNullOrEmpty(cliente.ClienteNome)) c.Nome = cliente.ClienteNome;
        if (!string.IsNullOrEmpty(cliente.ClienteEmail)) c.Email = cliente.ClienteEmail;
        if (!string.IsNullOrEmpty(cliente.ClienteTelefone)) c.Telefone = cliente.ClienteTelefone;
        if (cliente.ClienteAvatar is not null) c.Avatar = cliente.ClienteAvatar;
        if (!string.IsNullOrEmpty(cliente.ClienteSenha))
        {
            // bool isTrue = Sha3PasswordHasher.VerificarSenha(cliente.ClienteSenha, c.Senha);
            // if (isTrue) return "Erro: Esta senha é igual a sua senha anterior";
            string senhaCriptografada = Sha3PasswordHasher.HashearSenha(cliente.ClienteSenha);
            c.Senha = senhaCriptografada;
        }    
        if (!string.IsNullOrEmpty(cliente.ClienteBI)) c.BI = cliente.ClienteBI;
        if (!string.IsNullOrEmpty(cliente.ClientePais)) c.Pais = cliente.ClientePais;
        if (!string.IsNullOrEmpty(cliente.ClienteEstadoconta)) c.Estadoconta = cliente.ClienteEstadoconta;

        var response = await _repository.EditarPerfil(c);
        /*if (response.Contains("Sucesso"))
        {
            string fullpath = Path.Combine(Storage, "Usuario", c.Nome);

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }
            if(cliente.ClienteAvatar is not null)
            {
                string caminhoArquivo = Path.Combine(fullpath, cliente.ClienteAvatar.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await cliente.ClienteAvatar.CopyToAsync(stream);

            }   
        }*/

        string estado = cliente.ClienteEstadoconta;

        switch (estado)
        {
            case "ativada": estado = "A sua conta foi ativada com sucesso"; break;
            case "banida": estado = "A sua conta foi banida, para mais informações contacte o apoio ao cliente"; break;
            case "desativa": estado = "A sua conta ainda não foi aprovada!"; break;
            default: estado = "Não conseguimos identificar o estado da conta!"; break;
        }

        /*  var mensagem = new Mensagem()
          {
              PhoneNumber = cliente.ClienteTelefone,
              MessageBody = estado,
          };

          var sms = new EnviarMensagem()
          {
              Mensagem = mensagem
          };

         var i = await _isms.EnviarSMS(sms);

          var smsresp = new SMSResponse()
          {
              Sucesso = i.Sucesso,
              Mensagem = i.Mensagem,
          };



      return smsresp.Mensagem; */
        if (response.Contains("Sucesso")) return response;
        return response;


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
            ClienteAvatar = $"{URL.Server.URL}/Usuario/{c.Id}/{c.Avatar}",
            ClienteSenha = c.Senha,
            ClienteBI = c.BI,
            ClientePais = c.Pais,
            ClienteImgbiback =  $"{URL.Server.URL}/Usuario/{c.Id}/{c.Imgbiback}",
            ClienteImgbifront =  $"{URL.Server.URL}/Usuario/{c.Id}/{c.Imgbifront}",
            ClienteImgrosto =  $"{URL.Server.URL}/Usuario/{c.Id}/{c.Imgrosto}",
            ClienteEstadoconta = c.Estadoconta

        });

        return Response;

    }

   
}