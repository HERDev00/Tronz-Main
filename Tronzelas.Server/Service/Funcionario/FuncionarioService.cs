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
            Trabalhador = new FuncionarioModel
            {
                Nome = funcionario.FuncionarioNome,
                Email = funcionario.FuncionarioEmail,
                Telefone = funcionario.FuncionarioTelefone,
                Senha = funcionario.FuncionarioSenha,
                
            },

            Foto = funcionario.FuncionarioAvatar.Find(x => new Foto
            {
                Path = x.FotoPath
            })
        };
        return await _rep.CadastrarFuncionario(f);
    }

    public Task<string> CadastrarLote(LoteDTO lote)
    {
        throw new NotImplementedException();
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
