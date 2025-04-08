using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lote;

public class LoteRepository (AppDbContext context) : ILoteRepository
{
    private readonly AppDbContext _context = context;
    public async Task<IEnumerable<LoteModelResponse>> ListarLotes()
    {
        var query = from lote in _context.Tabelalote
        select new LoteModelResponse
        {
            Lote = lote,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lote.Id).ToList(),

        };
        return await query.ToListAsync();
       
    }

    public async Task<IEnumerable<LoteModelResponse>?> BuscarLotes(string lote)
    {
        var query = from lot in _context.Tabelalote
        where lot.Id == int.Parse(lote) || lot.Modelo == lote || lot.Matricula == lote
        select new LoteModelResponse
        {
            Lote = lot,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lot.Id).ToList(),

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
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lot.Id).ToList(),

        };
        return await query.FirstOrDefaultAsync();

    }
    public async Task<IEnumerable<LoteModelResponse>> ListarLotesPorVendedor(int vendedorFk)
    {
        var query = from lote in _context.Tabelalote
        where lote.VendedorFk == vendedorFk
        select new LoteModelResponse
        {
            Lote = lote,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lote.Id).ToList(),

        };
        return await query.ToListAsync();
    }

    public async Task<IEnumerable<LoteModelResponse>> ListarLotesPorCatalogo(int catalogoFk)
    {
        var query = from lote in _context.Tabelalote
        where lote.CatalogoFk == catalogoFk
        select new LoteModelResponse
        {
            Lote = lote,
            Fotos = _context.Tabelafoto.Where(f=> f.LoteFk == lote.Id).ToList(),

        };
        return await query.ToListAsync();
    }
}
