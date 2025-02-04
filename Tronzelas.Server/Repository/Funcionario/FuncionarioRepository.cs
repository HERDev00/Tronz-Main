using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Funcionario;

public class FuncionarioRepository (AppDbContext context) : IFuncionarioRepository
{
    private readonly AppDbContext _context = context;
    

    public async Task<string> BanirUsuario(int id)
    {
        var usu = await _context.Tabelacliente.FirstOrDefaultAsync(u=>u.Id==id);
        if(usu is null) return "Erro: O usuário que deseja banir não existe no banco!";

        if(usu.Estadoconta is false) return "Este usuário já foi banido";
        usu.Estadoconta = false;

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário banido com sucesso!" : 
        "Erro: Não foi possível banir!";
    }

    public async Task<string> DesbanirUsuario(int id)
    {
        var usu = await _context.Tabelacliente.FirstOrDefaultAsync(u=>u.Id==id);
        if(usu is null) return "Erro: O usuário que deseja desbanir não existe no banco!";

        if(usu.Estadoconta is true) return "Este usuário não está banido";
        usu.Estadoconta = true;

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Usuário desbanido com sucesso!" : 
        "Erro: Não foi possível desbanir!";
    }
    
    public async Task<IEnumerable<FuncionarioModel>> ListarFuncionario()
    {
       return await _context.Tabelafuncionario.ToListAsync();
    }
    
   /* public async Task<string> CadastrarFuncionario(FuncionarioModel funcionario)
    {
        var func = await _context.Tabelafuncionario.FirstOrDefaultAsync(f=> f.Email==funcionario.Email);
        if(func is not null) return "Erro: O funcionario que deseja cadastrar já existe!";

        await _context.Tabelafuncionario.AddAsync(funcionario);

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Funcionario cadastrado com sucesso" : 
        "Erro: Não foi possível cadastrar";

    }*/

    public async Task<string> EliminarFuncionario(int id)
    {
        var func = await _context.Tabelafuncionario.FirstOrDefaultAsync(f=> f.Id==id);
        if(func is null) return "Erro: O funcionário que deseja eliminar não existe";

        _context.Remove(func);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Funcionário eliminado com sucesso!" : 
        "Erro: Não foi possível eliminar o funcionário!";
    }
    
    public async Task<LoteModelResponse> VisualizarLote(int id)
    {
         var query = from lote in _context.Tabelalote
        select new LoteModelResponse
        {
            Lote = lote,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lote.Id).ToList(),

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
                foto.LoteFk = lote.Lote.Id;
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
        var lot = await _context.Tabelalote.FirstOrDefaultAsync(c=> c.Numerodocarro ==lote.Lote.Numerodocarro);
        if(lot is null) return "Erro: O lote que deseja editar não existe!";

       var response = string.Empty;
       
            lot.Tipodecarro = lote.Lote.Tipodecarro;
            lot.Modelo = lote.Lote.Modelo;
            lot.Fabricante = lote.Lote.Fabricante;
            lot.Numerodocarro = lote.Lote.Numerodocarro;
            lot.Mudancas = lote.Lote.Mudancas;
            lot.Tipodemotor = lote.Lote.Tipodemotor;
            lot.Cor = lote.Lote.Cor;
            lot.Notas = lote.Lote.Notas;
            lot.Estadodoveiculo = lote.Lote.Estadodoveiculo;
            lot.VendedorFk = lote.Lote.VendedorFk;
            lot.CatalogoFk = lote.Lote.CatalogoFk;
            await _context.SaveChangesAsync();
      

       return await _context.SaveChangesAsync()>0 ? "Sucesso: Lote editado com sucesso!" : 
       "Erro: Não foi possível editar o lote!";
    }
    
    public async Task<string> ExcluirLote(int id)
    {
        var lot = await _context.Tabelalote.FirstOrDefaultAsync(l=> l.Id==id);
        if(lot is null) return "Erro: O catálogo que deseja eliminar não existe!";
        _context.Remove(lot);
        var fotos =  await _context.Tabelafoto.Where(l=> l.LoteFk == id).ToListAsync();
        foreach (var foto in fotos)
        {
           _context.Tabelafoto.Remove(foto);
        }

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lote excluido com sucesso!" :
         "Erro: Não foi possível eliminar o lote!";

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
       var cat = await _context.Tabelacatalogo.FirstOrDefaultAsync(c=> c.Id == catalogo.Id);
       if(cat is null) return "Erro: O catálogo que deseja editar não existe";

       cat.Titulo = catalogo.Titulo;
       cat.Imagem = catalogo.Imagem;
       cat.Data = catalogo.Data;
       cat.Descricao = catalogo.Descricao;

       return await _context.SaveChangesAsync()>0 ? "Sucesso: Catálogo editado com sucesso!" : 
       "Erro: Não foi possível editar o catálogo!";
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
        var lei = await _context.Tabelaleilao.FirstOrDefaultAsync(l=> l.LoteFk==leilao.LoteFk);
        if(lei is null) return "Erro: O leilão que deseja editar não existe!";

        lei.Lanceinicial = leilao.Lanceinicial;
        lei.Lanceactual = leilao.Lanceactual;
        lei.LoteFk = leilao.LoteFk;
        
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão editado com sucesso!" : 
        "Erro: Não foi possível editar o leilão!";
    }

    public async Task<string> ExcluirLeilao (int id)
    {
        var lei = await _context.Tabelaleilao.FirstOrDefaultAsync(l=> l.Id==id);
        if(lei is null) return "Erro: O leilão que deseja eliminar não existe!";

        _context.Remove(lei);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão eliminado com sucesso!" :
         "Erro: Não foi possível eliminar o leilão!";
    }

    public async Task<string> FecharLeilao(int id)
    {
        var lei = await _context.Tabelaleilao.FirstOrDefaultAsync(l=> l.Id==id);
        if(lei is null) return "Erro: O leilão que deseja encerrar não existe!";

        if(lei.Estado is false) return "Erro: O leilão ainda não foi iniciado ou já foi encerrado!";
        lei.Estado = false;

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão encerrado com sucesso!" :
         "Erro: Não foi possível encerrar";

    }

    public async Task<string> IniciarLeilao(int id)
    {
        var lei = await _context.Tabelaleilao.FirstOrDefaultAsync(l=> l.Id==id);
        if(lei is null) return "Erro: O leilão que deseja iniciar não existe!";

        if(lei.Estado is true) return "Erro: O leilão já foi inicializado!";
        lei.Estado = true;

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Leilão inicializado com sucesso!" :
         "Erro: Não foi possível iniciar!";
    }

    public async Task<string> RemoverCatalogo(int id)
    {
        var cat = await _context.Tabelacatalogo.FirstOrDefaultAsync(c=> c.Id==id);
        if(cat is null) return "Erro: O catálogo que deseja eliminar não existe!";

        _context.Remove(cat);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Catálogo eliminado com sucesso!" :
         "Erro: Não foi possível eliminar o catálogo!";
    }

    public Task<string> CadastrarFuncionario(FuncionairoModelResponse funcionario)
    {
        throw new NotImplementedException();
    }

    /*public async Task<string> CadastrarFuncionario(FuncionairoModelResponse funcionario)
    {
        var resp = string.Empty;
       using var transacao = _context.Database.BeginTransaction();
        try
        {
            await _context.Tabelafuncionario.AddAsync(funcionario.Trabalhador);
            await _context.SaveChangesAsync();

            var trabalhador = await _context.Tabelafuncionario.OrderByDescending(t => t.Id).FirstOrDefaultAsync() ?? throw new Exception();

            if(funcionario.Foto != null)
            {
                funcionario.Foto.Id = trabalhador.Id;
                await _context.Tabelafoto.AddAsync(funcionario.Foto);
                await _context.SaveChangesAsync();
            }
            
           /* O CODIGO SÉRIA APENAS PARA UMA LISTA DE FOTOS, NO CASO O FOCO É APENAS UMA FOTO
           // foreach(var avatar in funcionario.Foto)
           // {
               // avatar.IdFuncionario = trabalhador.Id;
               // await _context.Tabelafoto.AddAsync(avatar);
               // await _context.SaveChangesAsync();
           // }

            await transacao.CommitAsync();
            resp = "Sucesso: Funcionário cadastrado com sucesso!";

        }
        catch (System.Exception)
        {
            await transacao.RollbackAsync();
            resp = "Erro: Não foi possível cadastrar o funcionário!";
        }

    }*/
}