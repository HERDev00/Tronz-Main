using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Funcionario;

public interface IFuncionarioRepository
{
 
   // Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
    Task<IEnumerable<FuncionarioModel>> ListarFuncionario();
    Task<string> CadastrarFuncionario (FuncionarioModel funcionario);
    Task <string> EditarFuncionario (FuncionarioModel funcionario);
    Task<string> EliminarFuncionario (FuncionarioModel funcionario);
    Task<ClienteModel?> BuscarCliente(ClienteModel cliente);
    Task<string> BanirUsuario (ClienteModel cliente);
    Task<LanceModel?> BuscarUltimoLance(int idLeilao);
    Task<LeilaoModel?> BuscarLeilao(LeilaoModel leilao);
    Task<string> CriarLeilao(LeilaoModel leilao);
    Task <string> EditarLeilao (LeilaoModel leilao);
    Task<string> ExcluirLeilao (LeilaoModel leilao);
    Task<string> CadastrarLote(LoteModelResponse lote);
    Task<LoteModelResponse?> BuscarLote(LoteModel lote);
    Task <string> EditarLote (LoteModel lote);
    Task<string> ExcluirLote (LoteModelResponse lote);
    Task<CatalogoModel?> BuscarCatalogo(CatalogoModel catalogo);
    Task <string> CriarCatalogo (CatalogoModel catalogo);
    Task <string> IniciarLeilao (int idcatalogo);
    Task <string> FecharLeilao (int idcatalogo);
    Task<string> EditarCatalogo (CatalogoModel catalogo);
    Task<string> RemoverCatalogo(CatalogoModel catalogo);
    Task <FuncionarioModel?> LogarContaFuncionario(FuncionarioModel funcionario);
    Task<FuncionarioModel?> BuscarFuncionario(FuncionarioModel funcionario);
    
   

}
