using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Funcionario;

namespace Tronzelas.Server.Service.Funcionario;

public class FuncionarioService(IFuncionarioRepository rep) : IFuncionarioService
{

    private readonly IFuncionarioRepository _rep = rep;

    public Task<string> BanirUsuario(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<string> CadastrarFuncionario(FuncionarioDTO funcionario)
    {
        if(funcionario is null) return "Erro: Informe os dados do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioNome)) return "Erro: Informe  nome do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioEmail)) return "Erro: Informe Emai do funcionario";
        if(string.IsNullOrEmpty(funcionario.FuncionarioSenha)) return "Erro: Informe senha do funcionario";
        if(funcionario.FuncionarioAvatar is null) return "Erro: indica a imagem do funcionario";
        var f = new FuncionairoModelResponse()
        {
            /*Trabalhador = new FuncionarioModel
            {
                Nome = funcionario.FuncionarioNome,
                Email = funcionario.FuncionarioEmail,
                Telefone = funcionario.FuncionarioTelefone,
                Avatar = funcionario.FuncionarioAvatar,
                Senha = funcionario.FuncionarioSenha,
            },

            /*Foto = funcionario.FuncionarioAvatar.Find(x => new Foto
            {
                Path = x.FotoPath
            })*/
        };
        return await _rep.CadastrarFuncionario(f);
    }

    public async Task<string> CadastrarLote(LoteDTO lote)
    {
        if(lote is null) return "Erro: Informe os dados do lote";
        if(string.IsNullOrEmpty(lote.LoteModelo)) return "Erro: Informe o modelo do veiculo no lote";
        if(string.IsNullOrEmpty(lote.LoteTipodecarro)) return"Erro: Informe o tipo de carro do lote";
        if(string.IsNullOrEmpty(lote.LoteFabricante)) return "Erro: Informe o fabricante do carro";
        if(string.IsNullOrEmpty(lote.LoteNumerodocarro)) return "Erro: Informe o número do carro";
        if(string.IsNullOrEmpty(lote.LoteTipodemotor)) return "Erro: Informe o tipo de motor do carro";
        if(string.IsNullOrEmpty(lote.LoteCor)) return "Erro: Informe a cor do veiculo";
        if(string.IsNullOrEmpty(lote.LoteNotas)) return "Erro: Descreva as condições do veiculo";
        if(string.IsNullOrEmpty(lote.LoteEstadodoveiculo)) return "Erro: Informe se o veiculo está em leilão ou se já foi leiloado";
        if(lote.Fotos is null) return "Erro: Selecione as fotos do veiculo";
        var l = new LoteModelResponse
        {
            Lote = new LoteModel
            {
                Tipodecarro = lote.LoteTipodecarro,
                Modelo = lote.LoteModelo,
                Fabricante = lote.LoteFabricante,
                Numerodocarro = lote.LoteNumerodocarro,
                Mudancas = lote.LoteMudancas,
                Tipodemotor = lote.LoteTipodemotor,
                Cor = lote.LoteCor,
                Notas = lote.LoteNotas,
                Estadodoveiculo = lote.LoteEstadodoveiculo,
            },

            Fotos = lote.Fotos.Select(x => new FotoModel
            {
                Path = x.FotoPath,
            })

        };
        return await _rep.CadastrarLote(l);

    }

    public Task<string> CriarCatalogo(CatalogoDTO catalogo)
    {
        throw new NotImplementedException();
    }

    public Task<string> CriarLeilao(LeilaoDTO leilao)
    {
        throw new NotImplementedException();
    }

    public Task<string> DesbanirUsuario(int id)
    {
        throw new NotImplementedException();
    }

    public Task<string> EditarCatalogo(CatalogoDTO catalogo)
    {
        throw new NotImplementedException();
    }

    public Task<string> EditarLeilao(LeilaoDTO leilao)
    {
        throw new NotImplementedException();
    }

    public Task<string> EditarLote(LoteDTO lote)
    {
        throw new NotImplementedException();
    }

    public Task<string> EliminarFuncionario(int id)
    {
        throw new NotImplementedException();
    }

    public Task<string> ExcluirLeilao(int id)
    {
        throw new NotImplementedException();
    }

    public Task<string> ExcluirLote(int id)
    {
        throw new NotImplementedException();
    }

    public Task<string> FecharLeilao(int id)
    {
        throw new NotImplementedException();
    }

    public Task<string> IniciarLeilao(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<FuncionarioDTO>> ListarFuncionario()
    {
        throw new NotImplementedException();
    }

    public Task<string> RemoverCatalogo(int id)
    {
        throw new NotImplementedException();
    }

    public Task<LoteDTO> VisualizarLote(int id)
    {
        throw new NotImplementedException();
    }
}
