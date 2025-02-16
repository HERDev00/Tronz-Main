using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Lance;

public class LanceRepository (AppDbContext context) : ILanceRepository
{
    private readonly AppDbContext _context = context;
   
    public async Task<string> AjustarLance(LanceModel lance)
    {
        _context.Tabelalance.Update(lance);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance editado com sucesso" : "Erro: Não foi possível editar este lance";
    }

    public async Task<string> ExcluirLance(LanceModel lance)
    {
        _context.Remove(lance);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance eliminado com sucesso!" :
        "Erro: Não foi possível eliminar o lance!";
    }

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

    public async Task<LanceModel> BuscarLance(int id)
    {
        return await _context.Tabelalance.FirstAsync(C => C.Id == id);
    }
}
