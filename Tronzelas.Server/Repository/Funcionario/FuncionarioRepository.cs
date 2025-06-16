using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;

namespace Tronzelas.Server.Repository.Funcionario;

public class FuncionarioRepository (AppDbContext context) : IFuncionarioRepository
{
    private readonly AppDbContext _context = context;
    

    public async Task<ClienteModel?> BuscarCliente(ClienteModel cliente)
    {
        var query = from client in _context.Tabelacliente
        where client.Id == cliente.Id || client.Email == cliente.Email || client.Nome == cliente.Nome || client.BI == cliente.BI
        select client;
        return await query.FirstOrDefaultAsync();
    }

    

    public async Task<string> BanirUsuario(ClienteModel cliente)
    {

        _context.Tabelacliente.Update(cliente);
        if(cliente.Estadoconta is "banida") return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário banido com sucesso!" : 
        "Erro: Não foi possível banir!";
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário desbanido com sucesso!" : 
        "Erro: Não foi possível desbanir!";
    }

    
    public async Task<FuncionarioModel?> BuscarFuncionario(FuncionarioModel funcionario)
    {
        var query = from func in _context.Tabelafuncionario
        where func.Id == funcionario.Id || func.Email == funcionario.Email || func.Nome == funcionario.Nome || func.Telefone == funcionario.Telefone
        select func;
        return await query.FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<FuncionarioModel>> ListarFuncionario()
    {
       return await _context.Tabelafuncionario.ToListAsync();
    }
    public async Task<FuncionarioModel?> LogarContaFuncionario(FuncionarioModel funcionario)
    {
        var query = from funcionar in _context.Tabelafuncionario
        where  funcionar.Email.ToLower() == funcionario.Email.ToLower()
        select funcionar;
        var func = await query.FirstOrDefaultAsync();
        if (func == null)
            return null;
        bool isValid = Sha3PasswordHasher.VerifyPassword(funcionario.Senha, func.Senha, 600_000);
        return isValid ? func : null;
    }
    
     public async Task<string> CadastrarFuncionario(FuncionarioModel funcionario)
    {
        await _context.Tabelafuncionario.AddAsync(funcionario);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Funcionario cadastrado com sucesso" : 
        "Erro: Não foi possível cadastrar";

    }

    public async Task <string> EditarFuncionario (FuncionarioModel funcionario)
    {
        _context.Tabelafuncionario.Update(funcionario);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão editado com sucesso!" : 
        "Erro: Não foi possível editar o leilão!";
    }

    public async Task<string> EliminarFuncionario(FuncionarioModel funcionario)
    {
       
        _context.Remove(funcionario);

        
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Funcionário eliminado com sucesso!" : 
        "Erro: Não foi possível eliminar o funcionário!";
    }
    
    public async Task<LoteModelResponse?> BuscarLote(LoteModel lote)
    {
        var query = from lot in _context.Tabelalote
        where lot.Id == lote.Id || lot.Modelo == lote.Modelo || lot.Matricula == lote.Matricula
        select new LoteModelResponse
        {
            Lote = lot,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lot.Id).OrderBy(f => f.Path).ToList(),
        };
        return await query.FirstOrDefaultAsync();

    }
    
    public async Task<string> CadastrarLote(LoteModelResponse lote)
    {
        var response = string.Empty;
        using var transacao = _context.Database.BeginTransaction(); 
        try
        {
            await _context.Tabelalote.AddAsync(lote.Lote);
            if (await _context.SaveChangesAsync() == 0) throw new Exception("Erro: Não foi possível salvar as alterações do lote");
            
            var _lote = await _context.Tabelalote.OrderByDescending(l => l.Id).FirstOrDefaultAsync() ?? throw new Exception();
            foreach (var foto in lote.Fotos)
            {
                foto.LoteFk = _lote.Id;
                await _context.Tabelafoto.AddAsync(foto);
                await _context.SaveChangesAsync();
            }
            LeilaoModel leilao = new LeilaoModel
            {
                LoteFk = _lote.Id,
                Estado = false,
                Lanceactual = lote.Lote.PrecoBase,
            };
            await _context.Tabelaleilao.AddAsync(leilao);
            if (await _context.SaveChangesAsync() == 0)
            throw new Exception("Erro: Não foi possível salvar as alterações do leilão");
            await transacao.CommitAsync();

            response = "Lote cadastrado com sucesso";
        }
        catch(System.Exception ex)
        {
            await transacao.RollbackAsync();
            response = "Erro: Não conseguimos cadastrar o veículo " + ex.Message;
        }
        return response;
        
    }

    public async Task<string> EditarLote(LoteModel lote)
    {
        var lot = await _context.Tabelalote.FirstOrDefaultAsync(l => l.Id == lote.Id);
        lot = lote;
        _context.Tabelalote.Update(lot);
        return await _context.SaveChangesAsync()>0 ? "Sucesso: Lote editado com sucesso!" : 
        "Erro: Não foi possível editar o lote!";
    }
    
    public async Task<string> ExcluirLote(LoteModelResponse lote)
    {
        _context.Tabelalote.Remove(lote.Lote);
        var fotos =  await _context.Tabelafoto.Where(l=> l.LoteFk == lote.Lote.Id).ToListAsync();
        foreach (var foto in fotos)
        {
           _context.Tabelafoto.Remove(foto);
        }

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lote excluido com sucesso!" :
         "Erro: Não foi possível eliminar o lote!";

    }

    public async Task<CatalogoModel?> BuscarCatalogo(CatalogoModel catalogo)
    {
        var query = from cat in _context.Tabelacatalogo
        where cat.Id == catalogo.Id || cat.Data == catalogo.Data || cat.Titulo == catalogo.Titulo
        select cat;
        return await query.FirstOrDefaultAsync();
    }
   
    public async Task<string> CriarCatalogo(CatalogoModel catalogo)
    {
        var cat = await _context.Tabelacatalogo.FirstOrDefaultAsync(c=> c.Data==catalogo.Data);
        if(cat is not null) return "Erro: O catálogo que deseja criar já existe!";

        await _context.Tabelacatalogo.AddAsync(catalogo);

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Catálogo criado com sucesso!" : 
        "Erro: Não foi possível criar o catálogo!";
    }
    public async Task<string> IniciarLeilao (int idcatalogo)
    {
        var response = string.Empty;
        using var transacao = _context.Database.BeginTransaction();
        try
        {
            var catalogo = await _context.Tabelacatalogo.FirstOrDefaultAsync(c => c.Id == idcatalogo);
            catalogo!.Status = "ativado";
            catalogo!.Data = DateTime.Now.ToUniversalTime();
            _context.Tabelacatalogo.Update(catalogo);
            if (await _context.SaveChangesAsync() == 0)
            throw new Exception("Erro: Não foi possível salvar as alterações do catálogo");
            
            var lotes = await _context.Tabelalote.Where(l => l.CatalogoFk == idcatalogo && l.Status == true).ToListAsync();
            if (lotes.Count == 0) return "Erro: Não existem lotes disponíveis para iniciar o leilão!";
            // Verifica se já existe um leilão ativo para o catálogo
            foreach (var lote in lotes)
            {
                var leilaoExistente = await _context.Tabelaleilao.FirstOrDefaultAsync(l => l.LoteFk == lote.Id);
                if (leilaoExistente is null) return "Erro: Não foi possível iniciar o leilão, leilão não encontrado!";
                leilaoExistente.Estado = true; // Define o estado do leilão como ativo
                _context.Tabelaleilao.Update(leilaoExistente);
                await _context.SaveChangesAsync();

            }
            await _context.SaveChangesAsync();
            
            await transacao.CommitAsync();

            response = "Sucesso: Leilão iniciado com sucesso!";
            }
        catch(System.Exception ex)
        {
            await transacao.RollbackAsync();
            response = "Erro: Não foi possível iniciar o leilão!" + ex.Message;
        }
        return response;
    }
    public async Task<string> FecharLeilao (int idcatalogo)
    {
        var response = string.Empty;
        using var transacao = _context.Database.BeginTransaction();
        try
        {
            var catalogo = await _context.Tabelacatalogo.FirstOrDefaultAsync(c => c.Id == idcatalogo);
            catalogo!.Status = "encerrado";
            catalogo!.Data = catalogo.Data.ToUniversalTime();
            _context.Tabelacatalogo.Update(catalogo);
            var lotes = await _context.Tabelalote.Where(l => l.CatalogoFk == idcatalogo && l.Status == true).ToListAsync();
            if (!lotes.Any()) return "Erro: Não existem lotes disponíveis para fechar o leilão!";
            // Verifica se já existe um leilão ativo para o catálogo
            foreach (var lote in lotes)
            {
                var leilaoExistente = await _context.Tabelaleilao.FirstOrDefaultAsync(l => l.LoteFk == lote.Id);
                if (leilaoExistente is null) return "Erro: Não foi possível fechar o leilão, leilão não encontrado!";
                leilaoExistente.Estado = false; // Define o estado do leilão como ativo
                _context.Tabelaleilao.Update(leilaoExistente);

            }
            await _context.SaveChangesAsync();
            
            await transacao.CommitAsync();

            response = "Sucesso: Leilão fechado com sucesso!";
            }
        catch(System.Exception ex)
        {
            await transacao.RollbackAsync();
            response = "Erro: Não foi possível fechar o leilão!" + ex.Message;
        }
        return response;
    }

    

    public async Task<string> EditarCatalogo(CatalogoModel catalogo)
    {
        _context.Tabelacatalogo.Update(catalogo);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Catálogo editado com sucesso!" :
        "Erro: Não foi possível editar o catálogo!";
    }

    public async Task<LeilaoModel?> BuscarLeilao(LeilaoModel leilao)
    {
        var query = from lei in _context.Tabelaleilao
        where lei.Id == leilao.Id || lei.LoteFk == leilao.LoteFk
        select lei;
        return await query.FirstOrDefaultAsync();
    }
      public async Task<LanceModel?> BuscarUltimoLance(int idLeilao)
    {
        var query = from Lance in _context.Tabelalance
        where Lance.LeilaoFk == idLeilao
        orderby Lance.Valor descending
        select Lance;
        return await query.FirstOrDefaultAsync();
    }

    public async Task<string> CriarLeilao(LeilaoModel leilao)
    {
        var lei = await _context.Tabelaleilao.FirstOrDefaultAsync(l=> l.LoteFk==leilao.LoteFk);
        if(lei is not null) return "Erro: O leilão que deseja criar já existe!";

        await _context.Tabelaleilao.AddAsync(leilao);

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão criado com sucesso!" : 
        "Erro: Não foi possível criar o leilão!";
    }

    public async Task<string> EditarLeilao (LeilaoModel leilao)
    {
        _context.Tabelaleilao.Update(leilao);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão editado com sucesso!" : 
        "Erro: Não foi possível editar o leilão!";
    }

    public async Task<string> ExcluirLeilao (LeilaoModel leilao)
    {

        _context.Remove(leilao);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão eliminado com sucesso!" :
         "Erro: Não foi possível eliminar o leilão!";
    }



    public async Task<string> RemoverCatalogo(CatalogoModel catalogo)
    {
       
        _context.Remove(catalogo);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Catálogo eliminado com sucesso!" :
         "Erro: Não foi possível eliminar o catálogo!";
    }

      
        
    
   
}

         
