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
        lance.Cliente.ClienteAvatar = URL.Server.URL + lance.Cliente.ClienteAvatar;
        Console.WriteLine(lance.Cliente.ClienteNome + ": " + lance.LanceValor + " no leilão " + lance.Leilao.LeilaoId);
        await Clients.Group(lance.Leilao.LeilaoId.ToString()).SendAsync("LanceRecebido", lance);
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
        cliente.ClienteAvatar = URL.Server.URL + cliente.ClienteAvatar;
        Console.WriteLine(cliente.ClienteNome + " entrou no leilão " + leilaoId);
        await Clients.Group($"Leilao {leilaoId}").SendAsync("ClienteEntrou", cliente);
        await Groups.AddToGroupAsync(Context.ConnectionId, leilaoId);
    }
    public async Task AdicionarAoLeilaoFuncionario(string leilaoId)
    {
        Console.WriteLine("Um funcionario está a acompanhar o leilão " + leilaoId);
        await Groups.AddToGroupAsync(Context.ConnectionId, leilaoId);
    }

    public async Task RemoverDoLeilao(string leilaoId, ClienteDTO cliente)
    {
        Console.WriteLine(cliente.ClienteNome + " saiu do leilão " + leilaoId);
        await Clients.Group($"Leilao {leilaoId}").SendAsync("ClienteSaiu", cliente);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, leilaoId);
    }

}
