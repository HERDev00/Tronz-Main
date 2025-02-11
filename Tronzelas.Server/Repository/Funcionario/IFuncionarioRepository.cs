using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Funcionario;

public interface IFuncionarioRepository
{
 
   // Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
    Task<FuncionarioModel> BuscarFuncionario(int id);
    Task<IEnumerable<FuncionarioModel>> ListarFuncionario();
    Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
    Task <string> EditarFuncionario (FuncionarioModel funcionario);
    Task<string> EliminarFuncionario (FuncionarioModel funcionario);
    Task<ClienteModel> BuscarCliente(int id);
    Task<string> BanirUsuario (ClienteModel cliente);
    Task<LeilaoModel> BuscarLeilao(int id);
    Task<string> CriarLeilao(LeilaoModel leilao);
    Task <string> EditarLeilao (LeilaoModel leilao);
    Task<string> ExcluirLeilao (LeilaoModel leilao);

    Task<string> CadastrarLote(LoteModelResponse lote);
    Task<LoteModelResponse> VisualizarLote(int id);
    Task <string> EditarLote (LoteModelResponse lote);
    Task<string> ExcluirLote (LoteModelResponse lote);
    Task<CatalogoModel> BuscarCatalogo(int id);
    Task <string> CriarCatalogo (CatalogoModel catalogo);
    Task <string> EditarCatalogo (CatalogoModel catalogo);
    Task<string> RemoverCatalogo(CatalogoModel catalogo);

}
