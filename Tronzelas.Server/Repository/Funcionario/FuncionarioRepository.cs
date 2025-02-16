using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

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
        if(cliente.Estadoconta is false) return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário banido com sucesso!" : 
        "Erro: Não foi possível banir!";
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário desbanido com sucesso!" : 
        "Erro: Não foi possível desbanir!";
    }

    
    public async Task<FuncionarioModel?> BuscarFuncionario(FuncionarioModel funcionario)
    {
        var query = from func in _context.Tabelafuncionario
        where func.Email == funcionario.Email || func.Nome == funcionario.Nome || func.Telefone == funcionario.Telefone
        select func;
        return await query.FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<FuncionarioModel>> ListarFuncionario()
    {
       return await _context.Tabelafuncionario.ToListAsync();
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
        where lot.Id == lote.Id || lot.Modelo == lote.Modelo || lot.Numerodocarro == lote.Numerodocarro
        select new LoteModelResponse
        {
            Lote = lot,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lot.Id).ToList(),

        };
        return await query.SingleAsync();

    }
    
    public async Task<string> CadastrarLote(LoteModelResponse lote)
    {
        var response = string.Empty;
        using var transacao = _context.Database.BeginTransaction(); 
        try
        {
            await _context.Tabelalote.AddAsync(lote.Lote);
            await _context.SaveChangesAsync();
            
            var _lote = await _context.Tabelalote.OrderByDescending(l => l.Id).FirstOrDefaultAsync() ?? throw new Exception();
            foreach (var foto in lote.Fotos)
            {
                foto.LoteFk = _lote.Id;
                await _context.Tabelafoto.AddAsync(foto);
                await _context.SaveChangesAsync();
            }
            await transacao.CommitAsync();
            response = "Lote cadastrado com sucesso";
        }
        catch(System.Exception)
        {
            await transacao.RollbackAsync();
            response = "Erro: Não conseguimos cadastrar o veículo";
        }
        return response;
        
    }

    public async Task<string> EditarLote(LoteModelResponse lote)
    {

        /*_context.Tabelalote.Update(lote.Lote);
        return await _context.SaveChangesAsync()>0 ? "Sucesso: Lote editado com sucesso!" : 
        "Erro: Não foi possível editar o lote!";*/

        
        var response = string.Empty;
        using var transacao = _context.Database.BeginTransaction(); 
        try
        {
             _context.Tabelalote.Update(lote.Lote);
            await _context.SaveChangesAsync();
            
            var _lote = await _context.Tabelalote.OrderByDescending(l => l.Id).FirstOrDefaultAsync() ?? throw new Exception();
            foreach (var foto in lote.Fotos)
            {
                var existingFotos = await _context.Tabelafoto.Where(f => f.LoteFk == _lote.Id).ToListAsync();
                var newFotos = lote.Fotos.ToList();

                var fotosToRemove = existingFotos.Where(ef => !newFotos.Any(nf => nf.Path == ef.Path)).ToList();
                _context.Tabelafoto.RemoveRange(fotosToRemove);
                await _context.SaveChangesAsync();

                foreach (var fot in newFotos)
                {
                    var existingFoto = existingFotos.FirstOrDefault(ef => ef.Id == foto.Id);
                    if (existingFoto != null)
                    {
                        _context.Entry(existingFoto).CurrentValues.SetValues(foto);
                    }
                    else
                    {
                        foto.LoteFk = _lote.Id;
                        await _context.Tabelafoto.AddAsync(foto);
                    }
                }
                await _context.SaveChangesAsync();
            }
            await transacao.CommitAsync();
            response = "Lote cadastrado com sucesso";
        }
        catch(System.Exception)
        {
            await transacao.RollbackAsync();
            response = "Erro: Não conseguimos cadastrar o veículo";
        }
        return response;
    }
    
    public async Task<string> ExcluirLote(LoteModelResponse lote)
    {
        
        _context.Remove(lote);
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

    public async Task<string> EditarCatalogo(CatalogoModel catalogo)
    {
        _context.Tabelacatalogo.Update(catalogo);
       return await _context.SaveChangesAsync()>0 ? "Sucesso: Catálogo editado com sucesso!" : 
       "Erro: Não foi possível editar o catálogo!";
    }

    public async Task<LeilaoModel?> BuscarLeilao(LeilaoModel leilao)
    {
        var query = from lei in _context.Tabelaleilao
        where lei.Id == leilao.Id || lei.LoteFk == leilao.LoteFk
        select lei;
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