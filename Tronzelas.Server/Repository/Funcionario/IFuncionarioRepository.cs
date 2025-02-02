using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Funcionario;

public interface IFuncionarioRepository
{
 
   // Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
   Task<string> CadastrarFuncionario (FuncionairoModelResponse funcionario);
    Task<IEnumerable<FuncionarioModel>> ListarFuncionario();
    Task<string> EliminarFuncionario (int id);
    Task<string> BanirUsuario (int id);
    Task<string> DesbanirUsuario (int id);
    Task<string> CriarLeilao(LeilaoModel leilao);
    Task <string> EditarLeilao (LeilaoModel leilao);
    Task<string> ExcluirLeilao (int id);
    Task<string> IniciarLeilao(int id);
    Task<string> FecharLeilao(int id);
    Task<string> CadastrarLote(LoteModelResponse lote);
    Task<LoteModelResponse> VisualizarLote(int id);
    Task <string> EditarLote (LoteModelResponse lote);
    Task<string> ExcluirLote (int id);
    Task <string> CriarCatalogo (CatalogoModel catalogo);
    Task <string> EditarCatalogo (CatalogoModel catalogo);
    Task<string> RemoverCatalogo(int id);

}
