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
        var leilao = await _context.Tabelaleilao.FirstOrDefaultAsync(l => l.Id == lance.LeilaoFk);
        
        var ultimoLance = await _context.Tabelalance.Where(l => l.LeilaoFk == lance.LeilaoFk)
        .OrderByDescending(l => l.Id).FirstOrDefaultAsync();

        if (ultimoLance != null && ultimoLance.ClienteFk == lance.ClienteFk)
        {
            return "Erro: Não podes fazer dois lances consecutivos.";
        }
        if (leilao != null && leilao.Lanceactual < lance.Valor)
        {
            leilao.Lanceactual = lance.Valor;
        }
        else if (leilao != null && leilao.Lanceactual >= lance.Valor)
        {
            return "Erro: O lance deve ser maior que o lance anterior.";
        }
        if (leilao == null)
        {
            return "Erro: Leilão não encontrado.";
        }
        _ = _context.Tabelaleilao.Update(leilao);
        await _context.Tabelalance.AddAsync(lance);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance cadastrado com sucesso" : 
        "Erro: Não foi possível cadastrar este lance";
    }

    public async Task<IEnumerable<LanceModelResponse>> ListarLances()
    {
        var query = from lance in _context.Tabelalance
        orderby lance.Data descending
        select new LanceModelResponse
        {
            Lance = lance,
            Cliente = _context.Tabelacliente.FirstOrDefault(c => c.Id == lance.ClienteFk) ?? new ClienteModel(),
            Leilao = _context.Tabelaleilao.FirstOrDefault(l => l.Id == lance.LeilaoFk) ?? new LeilaoModel()
        };
        return await query.ToListAsync();
    }
    public async Task<IEnumerable<LanceModelResponse>> ListarLancesLeilao(int id)
    {
        var query = from lance in _context.Tabelalance
        where lance.LeilaoFk == id
        orderby lance.Data descending
        select new LanceModelResponse
        {
            Lance = lance,
            Cliente = _context.Tabelacliente.FirstOrDefault(c => c.Id == lance.ClienteFk) ?? new ClienteModel(),
            Leilao = _context.Tabelaleilao.FirstOrDefault(l => l.Id == lance.LeilaoFk) ?? new LeilaoModel()
        };
        return await query.ToListAsync();
    }
    public async Task<IEnumerable<LanceModelResponse>> ListarLancesCliente(int id)
    {
        var query = from lance in _context.Tabelalance
        orderby lance.Data descending
        where lance.ClienteFk == id 
        select new LanceModelResponse
        {
            Lance = lance,
            Cliente = _context.Tabelacliente.FirstOrDefault(c => c.Id == lance.ClienteFk) ?? new ClienteModel(),
            Leilao = _context.Tabelaleilao.FirstOrDefault(l => l.Id == lance.LeilaoFk) ?? new LeilaoModel()
        };
        return await query.ToListAsync();
    }
   

    public async Task<LanceModelResponse?> BuscarLance(LanceModel lance)
    {
        var query = from l in _context.Tabelalance
        where l.Id == lance.Id
        select new LanceModelResponse
        {
            Lance = l,
            Cliente = _context.Tabelacliente.FirstOrDefault(c => c.Id == l.ClienteFk) ?? new ClienteModel(),
            Leilao = _context.Tabelaleilao.FirstOrDefault(x => x.Id == l.LeilaoFk) ?? new LeilaoModel()
        };
        return await query.FirstOrDefaultAsync();
    }
}
