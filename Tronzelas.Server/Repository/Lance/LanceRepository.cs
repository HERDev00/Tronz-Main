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
       var lan = await _context.Tabelalance.FirstOrDefaultAsync(l => l.Id == lance.Id );
        if(lan is null) return "Erro: Este lance não existe no banco";

        lan.Valor = lance.Valor;

        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance editado com sucesso" :
         "Erro: Não foi possível editar este lance";
    }

    public async Task<string> ExcluirLance(int id)
    {
        if( id < 1) return "Erro: Informe o id do lance que deseja eliminar!";

        var lan = await _context.Tabelalance.FirstOrDefaultAsync(l=> l.Id==id);
        if(lan is null) return "Erro: O lance que deseja eliminar não existe!";

        _context.Remove(lan);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance eliminado com sucesso!" :
         "Erro: Não foi possível eliminar o lance!";
    }

    public async Task<string> FazerLance(LanceModel lance)
    {
        var lan = await _context.Tabelalance.Where(l => l.LeilaoFk == lance.LeilaoFk).FirstOrDefaultAsync(l => l.Valor == lance.Valor);
        if(lan is not null) return "Erro: Este lance já existe neste Leilao";

        await _context.Tabelalance.AddAsync(lance);
        
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Lance cadastrado com sucesso" : 
        "Erro: Não foi possível cadastrar este lance";
    }
}
