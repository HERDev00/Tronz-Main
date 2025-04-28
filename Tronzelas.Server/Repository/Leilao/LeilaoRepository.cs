using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Leilao;

public class LeilaoRepository(AppDbContext context): ILeilaoRepository
{
    private readonly AppDbContext _context = context;
   
    public async Task<IEnumerable<LeilaoModel>> ListarLeiloes()
    {
        return await _context.Tabelaleilao.ToListAsync();
    }

    public async Task<LeilaoModel?> VisualizarLeilao(LeilaoModel leilao)
    {
        var query = from l in _context.Tabelaleilao
        where l.Id == leilao.Id  || l.LoteFk == leilao.LoteFk
        select l;
        return await query.FirstOrDefaultAsync();
    }
    
}
