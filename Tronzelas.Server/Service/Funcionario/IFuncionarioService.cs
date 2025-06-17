using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Funcionario;

public interface IFuncionarioService
{
   Task<string> CadastrarFuncionario (FuncionarioDTO funcionario);
    Task<IEnumerable<FuncionarioDTO>> ListarFuncionario();
    Task <string> EditarFuncionario (FuncionarioDTO funcionario);
    Task <FuncionarioDTO?> LogarContaFuncionario(FuncionarioDTO funcionario);
    Task<FuncionarioDTO?> BuscarFuncionario(FuncionarioDTO funcionario);
    Task<string> EliminarFuncionario (int id);
    Task<string> BanirUsuario (int id);
    Task<string> DesbanirUsuario (int id);
    Task<string> CriarLeilao(int idleilao);
    Task <string> EditarLeilao (LeilaoDTO leilao);
    Task<string> ExcluirLeilao (int id);
    Task <string> IniciarLeilao (int idcatalogo);
    Task <string> FecharLeilao (int idcatalogo);
    Task<LanceDTO?> BuscarUltimoLance(int idLeilao);
    Task<string> CadastrarLote(StoqueResponseDTO lote);
    Task <string> EditarLote (LoteDTOResponse lote);
    Task<string> ExcluirLote (int id);
    Task <string> CriarCatalogo (CatalogoDTO catalogo);
    Task <string> EditarCatalogo (CatalogoDTO catalogo);
    Task<string> RemoverCatalogo(int id);

}
