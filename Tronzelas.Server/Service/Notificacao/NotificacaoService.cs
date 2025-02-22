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
        if (notificacao == null) return "Informe os dados da notificação";
        if (string.IsNullOrEmpty(notificacao.NotificacaoMensagem)) return "Informe a mensagem da notificação";
        if (notificacao.NotificacaoData == DateTime.MinValue) return "Informe a data da notificação";
        if (string.IsNullOrEmpty(notificacao.NotificacaoEmissor)) return "Informe o emissor da notificação";
        if (string.IsNullOrEmpty(notificacao.NotificacaoReceptor)) return "Informe o receptor da notificação";
        if (notificacao.NotificacaoClienteFk < 1) return "Informe o cliente da notificação";
        if (notificacao.NotificacaoFuncionarioFk < 1) return "Informe o funcionário da notificação";

        /*var not = await _repository.BuscarNotificacao(new NotificacaoModel(){ Id = notificacao.NotificacaoId, 
        Mensagem = notificacao.NotificacaoMensagem});
        if(not != null) return "Erro: Notificação já cadastrada";*/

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