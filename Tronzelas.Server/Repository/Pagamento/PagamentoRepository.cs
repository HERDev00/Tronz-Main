using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Pagamento;

public class PagamentoRepository (AppDbContext context) : IPagamentoRepository
{
    private readonly AppDbContext _context = context;
    public async Task<PagamentoModel?> BuscarComprovativo(PagamentoModel pagamento)
    {
        var query = from pagamentos in _context.Tabelapagamento
        where pagamento.Id == pagamento.Id || pagamento.Comprovativo == pagamento.Comprovativo
        select pagamentos;
        return await query.FirstOrDefaultAsync();
    }    
    public async Task<string?> EliminarComprovativo(PagamentoModel pagamento)
    {
        _context.Remove(pagamento);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Comprovativo eliminado com sucesso" : 
        "Erro: Não conseguimos eliminar comprovativo";
    }
   
    public async Task<string> GuardarComprovativo(PagamentoModel pagamento)
    {
        await _context.Tabelapagamento.AddAsync(pagamento);
        return await _context.SaveChangesAsync() > 0 ? "Sucesso: Conta criada com sucesso!":
        "Erro: Não foi possivel criar conta";
    }

    public async Task<IEnumerable<PagamentoModel>> ListarComprovativos()
    {
        return await _context.Tabelapagamento.ToListAsync();
    }
}
