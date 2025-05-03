using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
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
        if(cliente.Estadoconta == false) return "Erro: Este usuario já foi banido";
        cliente.Estadoconta = false;

        return await _repository.BanirUsuario(cliente);
    }

    public async Task<string> DesbanirUsuario(int id)
    {
        if (id < 1) return "Informe o id do usuário que deseja banir";
        var cliente = await _repository.BuscarCliente(new ClienteModel { Id = id });
        if (cliente == null) return "Erro: Este cliente não existe no banco";
        if(cliente.Estadoconta == true) return "Erro: Este usuario não está banido";
        cliente.Estadoconta = true;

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
              
        });
        return Response;
    }

     public async Task<string> CadastrarFuncionario(FuncionarioDTO funcionario)
    {
        if(funcionario is null) return "Erro: Informe os dados do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioNome)) return "Erro: Informe  nome do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return "Erro: Informe Emai do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return "Erro: Informe senha do funcionario";
        if(funcionario.FuncionarioAvatar is null) return "Erro: indica a imagem do funcionario";
        var f = new FuncionarioModel()
        {
        
            Nome = funcionario.FuncionarioNome,
            Email = funcionario.FuncionarioEmail,
            Telefone = funcionario.FuncionarioTelefone,
            Avatar = funcionario.FuncionarioAvatar,
            Senha = funcionario.FuncionarioSenha,

        };

       

        var func = await _repository.BuscarFuncionario(f);
        if (func != null) return "Erro: Este funcionario já foi cadastrado";

        var response = await _repository.CadastrarFuncionario(f);

        if(!response.Contains("Sucesso")) return response;
       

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

        var smsresp = new SMSResponse
        {
            Sucesso = i.Sucesso,
            Mensagem = i.Mensagem
        };

        return smsresp.Mensagem;

    }
    public async Task <string> EditarFuncionario (FuncionarioDTO funcionario)
    {
        if(funcionario is null) return "Erro: Informe os dados do funcionario";
        if(funcionario.FuncionarioId < 1) return"Erro: Informe o id do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioNome)) return "Erro: Informe  nome do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return "Erro: Informe Emai do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return "Erro: Informe senha do funcionario";
        if(funcionario.FuncionarioAvatar is null) return "Erro: indica a imagem do funcionario";


        var func = await _repository.BuscarFuncionario(new FuncionarioModel { Id = funcionario.FuncionarioId});
        if (func == null) return "Erro: Funcionario não encontrado";

        func.Nome = funcionario.FuncionarioNome;
        func.Email = funcionario.FuncionarioEmail;
        func.Telefone = funcionario.FuncionarioTelefone;
        func.Avatar = funcionario.FuncionarioAvatar;
        func.Senha = funcionario.FuncionarioSenha;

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

   public async Task<string> EditarLote(LoteDTO lote)
{
    if (lote is null) return "Erro: Informe os dados do lote";
    if (lote.LoteId < 1) return "Erro: Informe o id do lote";
    if (string.IsNullOrEmpty(lote.LoteModelo)) return "Erro: Informe o modelo do veículo no lote";
    if (string.IsNullOrEmpty(lote.LoteTipodecarro)) return "Erro: Informe o tipo de carro do lote";
    if (string.IsNullOrEmpty(lote.LoteFabricante)) return "Erro: Informe o fabricante do carro";
    if (string.IsNullOrEmpty(lote.LoteMatricula)) return "Erro: Informe a matrícula (placa) do carro";
    if (string.IsNullOrEmpty(lote.LoteTipodemotor)) return "Erro: Informe o tipo de motor do carro";
    if (string.IsNullOrEmpty(lote.LoteCor)) return "Erro: Informe a cor do veículo";
    if (string.IsNullOrEmpty(lote.LoteNotas)) return "Erro: Descreva as condições do veículo";
    if (string.IsNullOrEmpty(lote.LoteEstadodoveiculo)) return "Erro: Informe o estado do veículo (em leilão ou leiloado)";

    var l = await _repository.BuscarLote(new LoteModel { Id = lote.LoteId });
    if (l is null) return "Erro: Este lote não existe no banco";

    var loteModel = new LoteModel
    {
        Id = lote.LoteId,
        Marca = lote.LoteMarca,
        Tipodecarro = lote.LoteTipodecarro,
        Modelo = lote.LoteModelo,
        Fabricante = lote.LoteFabricante,
        Matricula = lote.LoteMatricula,
        Mudancas = lote.LoteMudancas,
        Tipodemotor = lote.LoteTipodemotor,
        Cor = lote.LoteCor,
        Notas = lote.LoteNotas,
        Estadodoveiculo = lote.LoteEstadodoveiculo,
        CatalogoFk = lote.LoteCatalogoFk,
        PrecoBase = lote.LotePrecobase,
        Status = lote.LoteStatus,
        VendedorFk = lote.LoteVendedorFk,
    };

    return await _repository.EditarLote(loteModel);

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
        if (catalogo is null) return "Informe os dados do catalogo";
        if (string.IsNullOrEmpty(catalogo.CatalogoTitulo)) return "Erro: Informe o título do catálogo";
        if (string.IsNullOrEmpty(catalogo.CatalogoDescricao)) return "Erro: Informe a CatalogoDescricao do catálogo";
         if (string.IsNullOrEmpty(catalogo.CatalogoImagem)) return "Erro: Selecione a imagem do catálogo";
        if (catalogo.CatalogoData == default) return "Erro: Informe a data do catálogo";

        var Catalogo = await _repository.BuscarCatalogo(new CatalogoModel { Id = catalogo.CatalogoId });
        if(Catalogo is null) return "Erro: Este Catalogo não existe no banco";

       
            Catalogo.Id = catalogo.CatalogoId;
            Catalogo.Titulo = catalogo.CatalogoTitulo;
            Catalogo.Imagem = catalogo.CatalogoImagem;
            Catalogo.Data = catalogo.CatalogoData;
            Catalogo.Descricao = catalogo.CatalogoDescricao;
            

        return await _repository.EditarCatalogo(Catalogo);
    }

    public async Task<string> RemoverCatalogo(int id)
    {
        if (id < 1) return "Informe o id do catálogo";
        var catalogo = await _repository.BuscarCatalogo(new CatalogoModel { Id = id });
        if (catalogo is null) return "Erro: Não existe nenhum catálogo com este id.";
        return await _repository.RemoverCatalogo(catalogo);
    }

    public async Task<string> CriarLeilao(LeilaoDTO leilao)
    {
        if (leilao is null) return "Erro: Informe os dados do leilão";
       // if (leilao.LeilaoLanceinicial < 1) return "Erro: Informe o lance inicial do leilão";
        if (leilao.LeilaoLoteFk < 1) return "Erro: Informe o lote do leilão";


        var lei = new LeilaoModel()
        {
            Id = leilao.LeilaoId,
            Lanceactual = leilao.LeilaoLanceactual,
            Estado = true,
            LoteFk = leilao.LeilaoLoteFk,
        };

            return await _repository.CriarLeilao(lei);
    }

   
    public async Task<string> EditarLeilao(LeilaoDTO leilao)
    {
        if (leilao is null) return "Erro: Informe os dados do leilão";
       // if (leilao.LeilaoLanceinicial < 1) return "Erro: Informe o lance inicial do leilão";
        if (leilao.LeilaoLoteFk < 1) return "Erro: Informe o lote do leilão";

        var Leilao = await _repository.BuscarLeilao(new LeilaoModel { Id = leilao.LeilaoId });
        if (Leilao is null) return "Erro: Este leilão não existe no banco";

        //Leilao.Lanceinicial = leilao.LeilaoLanceinicial;
        Leilao.Lanceactual = leilao.LeilaoLanceactual;
        Leilao.Estado = leilao.LeilaoEstado;
        Leilao.LoteFk = leilao.LeilaoLoteFk;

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
   

   
    public async Task<string> FecharLeilao(int id)
    {
        if (id < 1) return "Informe o id do leilão";
        var leilao = await _repository.BuscarLeilao(new LeilaoModel { Id = id }); 
        if (leilao is null) return "Erro: Não existe nenhum leilão com este id.";
        if (!leilao.Estado) return "Erro: Este leilão já está fechado.";

        leilao.Estado = false;
        return await _repository.EditarLeilao(leilao);
    }

    public async Task<string> IniciarLeilao(int id)
    {
        if (id < 1) return "Informe o id do leilão";
        var leilao = await _repository.BuscarLeilao(new LeilaoModel { Id = id });
        if (leilao is null) return "Erro: Não existe nenhum leilão com este id.";
        if (leilao.Estado) return "Erro: Este leilão já está iniciado.";

        leilao.Estado = true;
        return await _repository.EditarLeilao(leilao);
    }

     public async Task<string> LogarContaFuncionario(FuncionarioDTO funcionario)
    {
        if (funcionario is null) return "Erro: Digite o dados da conta.";
        if (string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return "Email é obrigatório.";   
        if (string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return "Senha é obrigatória.";

        var p = new FuncionarioModel()
        {
            Email = funcionario.FuncionarioEmail,
            Senha = funcionario.FuncionarioSenha,
        };
        return await _repository.LogarContaFuncionario(p);
    }
     public async Task<FuncionarioDTO?> BuscarFuncionario(FuncionarioDTO funcionario)
    {
        var func = await _repository.BuscarFuncionario(new FuncionarioModel() { Id = funcionario.FuncionarioId, 
        Email = funcionario.FuncionarioEmail, Nome = funcionario.FuncionarioNome, Telefone = funcionario.FuncionarioTelefone});
        if (func is null) return null;
        var response = new FuncionarioDTO()
        {
            FuncionarioId = func.Id,
            FuncionarioNome = func.Nome,
            FuncionarioEmail = func.Email,
            FuncionarioTelefone = func.Telefone,
            FuncionarioAvatar = func.Avatar,
            FuncionarioSenha = func.Senha
            
        };
        return response;

    }

    
}


 /*"loteId": 1,
    "loteMarca": "Toyota",
    "loteTipodecarro": "SUV",
    "loteModelo": "RAV4",
    "loteFabricante": "Toyota Motor Corporation",
    "loteMatricula": "ABC1234",
    "loteMudancas": "Automático",
    "loteTipodemotor": "Gasolina",
    "loteCor": "Preto",
    "lotePrecobase": 25000,
    "loteNotas": "Carro em ótimo estado, sem sinistros.",
    "loteEstadodoveiculo": "Usado",
    "loteVendedorFk": 1,
    "loteCatalogoFk": 1,
    "loteStatus": false,
    "fotos": []*/