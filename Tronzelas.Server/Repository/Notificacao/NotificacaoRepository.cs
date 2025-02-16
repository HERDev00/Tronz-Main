using System;
using Microsoft.EntityFrameworkCore;
using Tronzelas.Server.Data;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Notificacao;

public class NotificacaoRepository(AppDbContext context) : INotificacaoRepository
{
    private readonly AppDbContext _context = context;
    public async Task<IEnumerable<NotificacaoModel>> ListarNotificacoes()
    {
        return await _context.Tabelanotificacao.ToListAsync();
    }

    public async Task<string> NotificarUsuario(NotificacaoModel notificacao)
    {
        await _context.Tabelanotificacao.AddAsync(notificacao);
        return await _context.SaveChangesAsync() > 0 ? "Notificação criada com sucesso." : "Erro ao salvar a notificação.";
    }

}
