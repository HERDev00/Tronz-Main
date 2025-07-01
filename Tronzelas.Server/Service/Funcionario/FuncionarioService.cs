using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Repository.Funcionario;
using Tronzelas.Server.Service.Sms;

namespace Tronzelas.Server.Service.Funcionario;



public class FuncionarioService(IFuncionarioRepository repository, ISMS isms) : IFuncionarioService
{

     private readonly ISMS _isms = isms;

    private readonly IFuncionarioRepository _repository = repository;
    private readonly string Storage = URL.Server.Storage;

    public async Task<string> BanirUsuario(int id)
    {
        if (id < 1) return "Informe o id do usuário que deseja banir";
        var cliente = await _repository.BuscarCliente(new ClienteModel { Id = id });


        if (cliente == null) return "Erro: Este Cliente não existe no banco";
        if(cliente.Estadoconta == "banido") return "Erro: Este usuario já está banido";
        if(cliente.Estadoconta == "desativada") return "Erro: Esta conta ainda não foi validada";
        cliente.Estadoconta = "banido";
        return await _repository.BanirUsuario(cliente);
    }

    public async Task<string> DesbanirUsuario(int id)
    {
        if (id < 1) return "Informe o id do usuário que deseja banir";
        var cliente = await _repository.BuscarCliente(new ClienteModel { Id = id });
        if (cliente == null) return "Erro: Este cliente não existe no banco";
        if(cliente.Estadoconta == "ativada") return "Erro: Este usuario não está banido";
        if(cliente.Estadoconta == "desativada") return "Erro: Esta conta ainda não foi validada";
        cliente.Estadoconta = "ativada";

        return await _repository.BanirUsuario(cliente);
    }

     public async Task<IEnumerable<FuncionarioDTO>> ListarFuncionario()
    {
        var lista = await _repository.ListarFuncionario();
        IEnumerable<FuncionarioDTO> Response = lista.Select(c => new FuncionarioDTO()
        {
            FuncionarioId = c.Id,
            FuncionarioNome = c.Nome,
            FuncionarioEmail = c.Email,
            FuncionarioTelefone = c.Telefone,
            FuncionarioAvatar = c.Avatar,
            FuncionarioSenha = c.Senha,
            FuncionarioAdmin = c.Admin,
              
        });
        return Response;
    }
    public async Task<FuncionarioDTO?> LogarContaFuncionario(FuncionarioDTO funcionario)
    {
        if (funcionario is null) return null;
        if (string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return null;   
        if (string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return null;
        
        var func = await _repository.LogarContaFuncionario(new FuncionarioModel() 
        {Email = funcionario.FuncionarioEmail, Senha = funcionario.FuncionarioSenha });
        if (func is null) return null;
        var response = new FuncionarioDTO()
        {
            FuncionarioId = func.Id,
            FuncionarioNome = func.Nome,
            FuncionarioEmail = func.Email,
            FuncionarioTelefone = func.Telefone,
            FuncionarioAvatar = func.Avatar,
            FuncionarioSenha = func.Senha,
            FuncionarioAdmin = func.Admin
        };
        return response;
    }
     public async Task<FuncionarioDTO?> BuscarFuncionario(FuncionarioDTO funcionario)
    {
        var func = await _repository.BuscarFuncionario(new FuncionarioModel() { Id = funcionario.FuncionarioId });
        if (func is null) return null;
        var response = new FuncionarioDTO()
        {
            FuncionarioId = func.Id,
            FuncionarioNome = func.Nome,
            FuncionarioEmail = func.Email,
            FuncionarioTelefone = func.Telefone,
            FuncionarioAvatar = func.Avatar,
            FuncionarioSenha = func.Senha,
            FuncionarioAdmin = func.Admin
            
        };
        return response;

    }

     public async Task<string> CadastrarFuncionario(FuncionarioDTO funcionario)
    {
        if(funcionario is null) return "Erro: Informe os dados do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioNome)) return "Erro: Informe  nome do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return "Erro: Informe Emai do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return "Erro: Informe senha do funcionario";
        if(funcionario.FuncionarioAvatar is null) return "Erro: indica a imagem do funcionario";
        
        string senhaCriptografada = Sha3PasswordHasher.HashearSenha(funcionario.FuncionarioSenha);
        var f = new FuncionarioModel()
        {
        
            Nome = funcionario.FuncionarioNome,
            Email = funcionario.FuncionarioEmail,
            Telefone = funcionario.FuncionarioTelefone,
            Avatar = funcionario.FuncionarioAvatar,
            Senha = senhaCriptografada,
            Admin = funcionario.FuncionarioAdmin,

        };

        var mensagem = new Mensagem
        {
           PhoneNumber = funcionario.FuncionarioTelefone,
           MessageBody = "Bem vindo a Tronzelas, você foi escolhido para fazer parte da equipe!",
        };

        var sms = new EnviarMensagem
        {
           Mensagem = mensagem
        };

        
        var i = await _isms.EnviarSMS(sms);

        if (i is null) return "Erro: Não foi possível enviar a mensagem de boas-vindas";
        var smsresp = new SMSResponse
        {
            Sucesso = i.Sucesso,
            Mensagem = i.Mensagem
        };

        var func = await _repository.BuscarFuncionario(f);
        if (func != null) return "Erro: Este funcionario já foi cadastrado";

        var response = await _repository.CadastrarFuncionario(f);

        if(response.Contains("Sucesso")) return response;
         

        return smsresp.Mensagem;

        


    }
    public async Task <string> EditarFuncionario (FuncionarioDTO funcionario)
    {
        if(funcionario is null) return "Erro: Informe os dados do funcionario";
        if(funcionario.FuncionarioId < 1) return"Erro: Informe o id do funcionario";


        var func = await _repository.BuscarFuncionario(new FuncionarioModel { Id = funcionario.FuncionarioId});
        if (func == null) return "Erro: Funcionario não encontrado";
        string senhaCriptografada = Sha3PasswordHasher.HashearSenha(funcionario.FuncionarioSenha);

        if (!string.IsNullOrEmpty(funcionario.FuncionarioNome)) func.Nome = funcionario.FuncionarioNome;
        if(!string.IsNullOrEmpty(funcionario.FuncionarioEmail)) func.Email = funcionario.FuncionarioEmail;
        if(!string.IsNullOrEmpty(funcionario.FuncionarioTelefone)) func.Telefone = funcionario.FuncionarioTelefone;
        if(!string.IsNullOrEmpty(funcionario.FuncionarioAvatar)) func.Avatar = funcionario.FuncionarioAvatar;
        if(!string.IsNullOrEmpty(funcionario.FuncionarioSenha)) func.Senha = senhaCriptografada;
        if(!string.IsNullOrEmpty(funcionario.FuncionarioAdmin.ToString())) func.Admin = funcionario.FuncionarioAdmin;

        return await _repository.EditarFuncionario(func);
    }

     public async Task<string> EliminarFuncionario(int id)
    {
        if (id < 1) return "Informe o id do funcionario";
        var funcionario = await _repository.BuscarFuncionario(new FuncionarioModel { Id = id });
        if (funcionario is null) return "Erro: Não existe nenhum funcionário com este id";

        return await _repository.EliminarFuncionario(funcionario);
    }
    
    public async Task<string> CadastrarLote(StoqueResponseDTO lote)
    {
        if(lote is null) return "Erro: Informe os dados do lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteModelo)) return "Erro: Informe o modelo do veiculo no lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteTipodecarro)) return"Erro: Informe o tipo de carro do lote";
        if(string.IsNullOrEmpty(lote.Loteres.LoteFabricante)) return "Erro: Informe o fabricante do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteMatricula)) return "Erro: Informe o número do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteTipodemotor)) return "Erro: Informe o tipo de motor do carro";
        if(string.IsNullOrEmpty(lote.Loteres.LoteCor)) return "Erro: Informe a cor do veiculo";
        if(string.IsNullOrEmpty(lote.Loteres.LoteNotas)) return "Erro: Descreva as condições do veiculo";
        if(string.IsNullOrEmpty(lote.Loteres.LoteEstadodoveiculo)) return "Erro: Informe se o veiculo está em leilão ou se já foi leiloado";
        if(lote.Files is null) return "Erro: Selecione as fotos do veiculo";
        //if(lote.Loteres.LoteCatalogoFk < 1) return "Erro: Informe o catalogo do veiculo";
        //if(lote.Loteres.LoteVendedorFk < 1) return "Erro: Informe o vendedor do veiculo";
        
        var Lote = await _repository.BuscarLote(new LoteModel { Id = lote.Loteres.LoteId, Matricula = lote.Loteres.LoteMatricula });
        if(Lote is not null) return "Erro: Este lote já foi cadastrado";

        var l = new LoteModelResponse
        {
            Lote = new LoteModel
            {
                Marca = lote.Loteres.LoteMarca,
                Tipodecarro = lote.Loteres.LoteTipodecarro,
                Modelo = lote.Loteres.LoteModelo,
                Fabricante = lote.Loteres.LoteFabricante,
                Matricula = lote.Loteres.LoteMatricula,
                Mudancas = lote.Loteres.LoteMudancas,
                PrecoBase = lote.Loteres.LotePrecobase,
                Tipodemotor = lote.Loteres.LoteTipodemotor,
                Cor = lote.Loteres.LoteCor,
                Notas = lote.Loteres.LoteNotas,
                Estadodoveiculo = lote.Loteres.LoteEstadodoveiculo,
                CatalogoFk = lote.Loteres.LoteCatalogoFk,
                VendedorFk = lote.Loteres.LoteVendedorFk,
                Status = lote.Loteres.LoteStatus, // Lote inicialmente não está disponível para leilão
            },

            Fotos = lote.Files.Select(x => new FotoModel
            {
                Path = x.FileName,
            })

        };
        var response = await _repository.CadastrarLote(l);

         if (response.Contains("sucesso"))
         {
            string fullpath = Path.Combine(Storage, "Lotes", l.Lote.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }

            foreach (var item in lote.Files)
            {
                string caminhoArquivo = Path.Combine(fullpath, item.FileName);
                await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
                await item.CopyToAsync(stream);
            }

         }
        return response;

    }

   public async Task<string> EditarLote(LoteDTOResponse lote)
{
    if (lote is null) return "Erro: Informe os dados do lote";
    if (lote.LoteId < 1) return "Erro: Informe o id do lote";
   
    var l = await _repository.BuscarLote(new LoteModel { Id = lote.LoteId });
    if (l is null) return "Erro: Este lote não existe no banco";
     
    if (!string.IsNullOrEmpty(lote.LoteModelo))  l.Lote.Modelo = lote.LoteModelo;
    if (!string.IsNullOrEmpty(lote.LoteMarca) ) l.Lote.Marca = lote.LoteMarca;
    if (!string.IsNullOrEmpty(lote.LoteStatus.ToString())) l.Lote.Status = lote.LoteStatus;
    if (!string.IsNullOrEmpty(lote.LoteMudancas)) l.Lote.Mudancas = lote.LoteMudancas;
    if (!string.IsNullOrEmpty(lote.LoteFabricante)) l.Lote.Fabricante = lote.LoteFabricante;
    if (!string.IsNullOrEmpty(lote.LoteMatricula)) l.Lote.Matricula = lote.LoteMatricula;
    if (!string.IsNullOrEmpty(lote.LoteTipodecarro)) l.Lote.Tipodecarro = lote.LoteTipodecarro;
    if (!string.IsNullOrEmpty(lote.LoteTipodemotor)) l.Lote.Tipodemotor = lote.LoteTipodemotor;
    if (!string.IsNullOrEmpty(lote.LoteCor)) l.Lote.Cor = lote.LoteCor;
    if (!string.IsNullOrEmpty(lote.LoteNotas)) l.Lote.Notas = lote.LoteNotas;
    if (!string.IsNullOrEmpty(lote.LoteEstadodoveiculo)) l.Lote.Estadodoveiculo = lote.LoteEstadodoveiculo;
    if (!string.IsNullOrEmpty(lote.LoteStatus.ToString())) l.Lote.Status = lote.LoteStatus;
    if (lote.LotePrecobase > 0) l.Lote.PrecoBase = lote.LotePrecobase;
    if (lote.LoteVendedorFk > 0) l.Lote.VendedorFk = lote.LoteVendedorFk;
    if (lote.LoteCatalogoFk > 0) l.Lote.CatalogoFk = lote.LoteCatalogoFk;

    return await _repository.EditarLote(l.Lote);

}


     public async Task<string> ExcluirLote(int id)
    {
        if (id < 1) return "Informe o id do lote";
        var lote = await _repository.BuscarLote(new LoteModel { Id = id });
        if (lote is null) return "Erro: Não existe nenhum lote com este id.";
        return await _repository.ExcluirLote(lote);
    }

    public async Task<string> CriarCatalogo(CatalogoDTO catalogo)
    {
        if (catalogo is null) return "Erro: Informe os dados do catálogo";
        if (string.IsNullOrEmpty(catalogo.CatalogoTitulo)) return "Erro: Informe o título do catálogo";
        if (string.IsNullOrEmpty(catalogo.CatalogoDescricao)) return "Erro: Informe a CatalogoDescricao do catálogo";
        if (catalogo.Imagem is null) return "Erro: Selecione a imagem do catálogo";
        if (catalogo.CatalogoData == default) return "Erro: Informe a data do catálogo";

        var Catalogo = await _repository.BuscarCatalogo(new CatalogoModel { Id = catalogo.CatalogoId });
        if(Catalogo is not null) return "Erro: Este Catalogo já foi cadastrado";

        var c = new CatalogoModel
        {
            Titulo = catalogo.CatalogoTitulo,
            Descricao = catalogo.CatalogoDescricao,
            Imagem = catalogo.Imagem.FileName,
            Data = catalogo.CatalogoData,
            Status = "desativado",
        };


        var response = await _repository.CriarCatalogo(c);
        
        if (response.Contains("Sucesso"))
        {
            string fullpath = Path.Combine(Storage, "Catalogos", c.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }
            string caminhoArquivo = Path.Combine(fullpath, catalogo.Imagem.FileName);
            await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
            await catalogo.Imagem.CopyToAsync(stream);       
        }
        return response;
    }

    public async Task<string> EditarCatalogo(CatalogoDTO catalogo)
    {
        if (catalogo.CatalogoId < 1) return "Erro: Informe o id do catalogo";
        if (catalogo is null) return "Informe os dados do catalogo";

        var Catalogo = await _repository.BuscarCatalogo(new CatalogoModel { Id = catalogo.CatalogoId });
        if (Catalogo is null) return "Erro: Este Catalogo não existe no banco";
        Catalogo.Data = Catalogo.Data.ToUniversalTime();

        if (!string.IsNullOrEmpty(catalogo.CatalogoTitulo)) Catalogo.Titulo = catalogo.CatalogoTitulo;
        if (!string.IsNullOrEmpty(catalogo.CatalogoDescricao)) Catalogo.Descricao = catalogo.CatalogoDescricao;
        if (catalogo.Imagem is not null) Catalogo.Imagem = catalogo.Imagem.FileName;
        if (!string.IsNullOrEmpty(catalogo.CatalogoStatus)) Catalogo.Status = catalogo.CatalogoStatus;
        if (catalogo.CatalogoData != default) Catalogo.Data = catalogo.CatalogoData.ToUniversalTime();
        if (catalogo.Imagem is not null) Catalogo.Imagem = catalogo.Imagem.FileName;

        var response = await _repository.EditarCatalogo(Catalogo);
        if (response.Contains("Sucesso") && catalogo.Imagem is not null)
        {
            string fullpath = Path.Combine(Storage, "Catalogos", Catalogo.Id.ToString());

            if (!Directory.Exists(fullpath))
            {
                Directory.CreateDirectory(fullpath);
            }
            string caminhoArquivo = Path.Combine(fullpath, catalogo.Imagem.FileName);
            await using var stream = new FileStream(caminhoArquivo, FileMode.Create);
            await catalogo.Imagem.CopyToAsync(stream);       
        }
        return response;
    }

    public async Task<string> RemoverCatalogo(int id)
    {
        if (id < 1) return "Informe o id do catálogo";
        var catalogo = await _repository.BuscarCatalogo(new CatalogoModel { Id = id });
        if (catalogo is null) return "Erro: Não existe nenhum catálogo com este id.";
        return await _repository.RemoverCatalogo(catalogo);
    }

    public async Task<string> CriarLeilao(int idlote)
    {
        if (idlote < 1) return "Erro: Informe o id do lote";
        var lote = await _repository.BuscarLote(new LoteModel { Id = idlote });
        if (lote is null) return "Erro: Este lote não existe no banco";
        if (lote.Lote.Status == false) return "Erro: Este lote não está disponível para leilão";
        var lei = new LeilaoModel()
        {
            Lanceactual = lote.Lote.PrecoBase,
            LoteFk = idlote,
            Estado = false,
        };
        return await _repository.CriarLeilao(lei);
    }

   
    public async Task<string> EditarLeilao(LeilaoDTO leilao)
    {
        if (leilao is null) return "Erro: Informe os dados do leilão";
        if (leilao.LeilaoLoteFk < 1) return "Erro: Informe o lote do leilão";

        var Leilao = await _repository.BuscarLeilao(new LeilaoModel { Id = leilao.LeilaoId });
        if (Leilao is null) return "Erro: Este leilão não existe no banco";

        if (leilao.LeilaoLanceactual > 0 ) Leilao.Lanceactual = leilao.LeilaoLanceactual;
        if (!string.IsNullOrEmpty(leilao.LeilaoEstado.ToString())) Leilao.Estado = leilao.LeilaoEstado;
        if (leilao.LeilaoLoteFk > 0 ) Leilao.LoteFk = leilao.LeilaoLoteFk;

        return await _repository.EditarLeilao(Leilao);
    }

    public async Task<string> ExcluirLeilao(int id)
    {
        if (id < 1) return "Informe o id do leilão";
        var leilao = await _repository.BuscarLeilao(new LeilaoModel { Id = id });
        if (leilao is null) return "Erro: Não existe nenhum leilão com este id.";
        return await _repository.ExcluirLeilao(leilao);
    }
      public async Task<LanceDTO?> BuscarUltimoLance(int idLeilao)
    {
        if(idLeilao < 1) return null;
        
        var c = await _repository.BuscarUltimoLance(idLeilao);
        if (c == null) return null;
        
        LanceDTO Response = new LanceDTO()
        {
            LanceId = c.Id,
            LanceValor = c.Valor,
            LanceData = c.Data,
            Leilao = new LeilaoDTO()
            {
                LeilaoId = c.LeilaoFk
            },
            Cliente = new ClienteDTO()
            {
                ClienteId = c.ClienteFk
            }

        };

        return Response;

    }
   

   
    public async Task<string> FecharLeilao(int idcatalogo)
    {
         if (idcatalogo < 1) return "Informe o id do catalogo";
        var cat = await _repository.BuscarCatalogo(new CatalogoModel { Id = idcatalogo });
        if (cat is null) return "Erro: Este catalogo não existe no banco";
        if (cat.Status == "desativado") return "Erro: Este catalogo ainda não foi ativado";
        return await _repository.FecharLeilao(idcatalogo);
    }

    public async Task<string> IniciarLeilao(int idcatalogo)
    {
        if (idcatalogo < 1) return "Informe o id do catalogo";
        var cat = await _repository.BuscarCatalogo(new CatalogoModel { Id = idcatalogo });
        if (cat is null) return "Erro: Este catalogo não existe no banco";
        if (cat.Status == "desativado") return "Erro: Este catalogo ainda não foi ativado";
        if (cat.Status == "ativado") return "Erro: Este catalogo já está em leilão";
        return await _repository.IniciarLeilao(idcatalogo);
    }

     

    
}
