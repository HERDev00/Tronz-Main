using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Leilao;

public class LeilaoRepository(AppDbContext context): ILeilaoRepository
{
    private readonly AppDbContext _context = context;
   
    public async Task<IEnumerable<LeilaoModelResponse>> ListarLeiloes()
    {
        var query = from lote in _context.Tabelalote
        select new LeilaoModelResponse
        {
            Lote = lote,
            Leilao = _context.Tabelaleilao.FirstOrDefault(l => l.LoteFk == lote.Id) ?? new LeilaoModel(),
            Foto = _context.Tabelafoto.FirstOrDefault(f => f.LoteFk == lote.Id) ?? new FotoModel(),
        };
        return await query.ToListAsync();
    }

    public async Task<LeilaoModel?> VisualizarLeilao(LeilaoModel leilao)
    {
        var query = from l in _context.Tabelaleilao
        where l.Id == leilao.Id  || l.LoteFk == leilao.LoteFk
        select l;
        return await query.FirstOrDefaultAsync();
    }
    
}
