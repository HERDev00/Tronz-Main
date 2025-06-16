using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lote;

public class LoteRepository (AppDbContext context) : ILoteRepository
{
    private readonly AppDbContext _context = context;
    public async Task<string> SubmeterLote(LoteModelResponse lote)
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
    public async Task<IEnumerable<LoteModelResponse>> ListarLotes()
    {
        var query = from lote in _context.Tabelalote
                    select new LoteModelResponse
                    {
                        Lote = lote,
                        Fotos = _context.Tabelafoto.Where(f => f.LoteFk == lote.Id).OrderBy(f => f.Path).ToList(),

                    };
        return await query.ToListAsync();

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
   
}
