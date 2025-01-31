using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.Notificacao;

public interface INotificacaoRepository
{
    Task<IEnumerable<NotificacaoModel>> ListarNotificacoes();
    Task<string> NotificarUsuario(NotificacaoModel notificacao);

}
