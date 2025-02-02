using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Funcionario;

public interface IFuncionarioService
{
    // Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
   Task<string> CadastrarFuncionario (FuncionarioDTO funcionario);
    Task<IEnumerable<FuncionarioDTO>> ListarFuncionario();
    Task<string> EliminarFuncionario (int id);
    Task<string> BanirUsuario (int id);
    Task<string> DesbanirUsuario (int id);
    Task<string> CriarLeilao(LeilaoDTO leilao);
    Task <string> EditarLeilao (LeilaoDTO leilao);
    Task<string> ExcluirLeilao (int id);
    Task<string> IniciarLeilao(int id);
    Task<string> FecharLeilao(int id);
    Task<string> CadastrarLote(LoteDTO lote);
    Task<LoteDTO> VisualizarLote(int id);
    Task <string> EditarLote (LoteDTO lote);
    Task<string> ExcluirLote (int id);
    Task <string> CriarCatalogo (CatalogoDTO catalogo);
    Task <string> EditarCatalogo (CatalogoDTO catalogo);
    Task<string> RemoverCatalogo(int id);
}
