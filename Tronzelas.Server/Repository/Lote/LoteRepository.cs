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

}
