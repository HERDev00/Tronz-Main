using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.Notificacao;

public interface INotificacaoService
{
    Task<IEnumerable<NotificacaoDTO>> ListarNotificacoes();
    Task<string> NotificarUsuario(NotificacaoDTO notificacao);
}
