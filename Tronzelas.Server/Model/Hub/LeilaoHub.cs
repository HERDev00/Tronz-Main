using System;
using Microsoft.AspNetCore.SignalR;

namespace Tronzelas.Server.Model.Hubs;

public class LeilaoHub : Hub
{
    public async Task EnviarNotificacao(string mensagem)
    {
        await Clients.All.SendAsync("ReceberNotificacao", mensagem);
    }

    public async Task EnviarMensagem(string mensagem)
    {
        Console.WriteLine(mensagem);
        await Clients.All.SendAsync("MensagemRecebida", mensagem);
    }

    public async Task EnviarNotificacaoParaCliente(string clienteId, string mensagem)
    {
        await Clients.User(clienteId).SendAsync("ReceberNotificacao", mensagem);
    }

    public async Task EnviarNotificacaoParaLeilao(string leilaoId, string mensagem)
    {
        await Clients.Group(leilaoId).SendAsync("DarLance", mensagem);
    }

    public async Task AdicionarAoLeilao(string leilaoId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, leilaoId);
    }

    public async Task RemoverDoLeilao(string leilaoId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, leilaoId);
    }
}
