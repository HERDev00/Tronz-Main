using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Repository.Notificacao;

namespace Tronzelas.Server.Service.Notificacao;

public class NotificacaoService (INotificacaoRepository repository): INotificacaoService
{
    private readonly INotificacaoRepository _repository = repository;

    public async Task<IEnumerable<NotificacaoDTO>> ListarNotificacoes()
    {
        var response = await _repository.ListarNotificacoes();

        return  response.Select(x => new NotificacaoDTO()
        {
            NotificacaoId = x.Id,
            NotificacaoMensagem = x.Mensagem,
            NotificacaoData = x.Data,
            NotificacaoEmissor = x.Emissor,
            NotificacaoReceptor = x.Receptor,
            NotificacaoFuncionarioFk = x.FuncionarioFk,
            NotificacaoClienteFk = x.ClienteFk

        });
    }

    public async Task<string> NotificarUsuario(NotificacaoDTO notificacao)
    {

            return await _repository.NotificarUsuario(new NotificacaoModel()
            {
            Id = notificacao.NotificacaoId,
            Mensagem = notificacao.NotificacaoMensagem,
            Data = notificacao.NotificacaoData,
            Emissor = notificacao.NotificacaoEmissor,
            Receptor = notificacao.NotificacaoReceptor,
            FuncionarioFk = notificacao.NotificacaoFuncionarioFk,
            ClienteFk = notificacao.NotificacaoClienteFk

            }); 
        
        
    }

    
}