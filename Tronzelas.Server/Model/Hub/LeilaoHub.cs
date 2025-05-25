using System;
using Microsoft.AspNetCore.SignalR;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Model.Hubs;

public class LeilaoHub : Hub
{
    public async Task EnviarNotificacao(string mensagem)
    {
        await Clients.All.SendAsync("ReceberNotificacao", mensagem);
    }

    public async Task DarLance(LanceDTO lance)
    {
        Console.WriteLine(lance.Cliente.ClienteNome + ": " + lance.LanceValor + " no leilão " + lance.Leilao.LeilaoId);
        await Clients.Group(lance.Leilao.LeilaoId.ToString()).SendAsync("LanceRecebido", lance);
        //await Clients.All.SendAsync("LanceRecebido", lance);
    }

    public async Task EnviarNotificacaoParaCliente(string clienteId, string mensagem)
    {
        await Clients.User(clienteId).SendAsync("ReceberNotificacao", mensagem);
    }

    public async Task EnviarNotificacaoParaLeilao(string leilaoId, string mensagem)
    {
        await Clients.Group(leilaoId).SendAsync("DarLance", mensagem);
    }

    public async Task AdicionarAoLeilao(string leilaoId, ClienteDTO cliente)
    {
        Console.WriteLine(cliente.ClienteNome + " entrou no leilão " + leilaoId);
        await Clients.Group(leilaoId).SendAsync("ClienteEntrou", cliente);
        await Groups.AddToGroupAsync(Context.ConnectionId, leilaoId);
    }

    public async Task RemoverDoLeilao(string leilaoId,  ClienteDTO cliente)
    {
        Console.WriteLine(cliente.ClienteNome + " saiu do leilão " + leilaoId);
        await Clients.Group(leilaoId).SendAsync("ClienteSaiu", cliente);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, leilaoId);
    }

}
