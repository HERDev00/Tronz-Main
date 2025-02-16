using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public class LanceRepository (AppDbContext context) : ILanceRepository
{
    private readonly AppDbContext _context = context;
    
    public async Task<string> FazerLance(LanceModel lance)
    {
        await _context.Tabelalance.AddAsync(lance);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance cadastrado com sucesso" : 
        "Erro: Não foi possível cadastrar este lance";
    }

    public async Task<IEnumerable<LanceModel>> ListarLances(int idCliente)
    {
        return await _context.Tabelalance.Where(l => l.ClienteFk == idCliente).ToListAsync();
    }

    public async Task<LanceModel?> BuscarLance(LanceModel lance)
    {
        var query = from l in _context.Tabelalance
        where l.Id == lance.Id
        select l;
        return await query.FirstOrDefaultAsync();
    }
}
