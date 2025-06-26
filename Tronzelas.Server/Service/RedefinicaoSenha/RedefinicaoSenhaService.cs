using System;
using Tronzelas.Client.DTO;
using Tronzelas.Server.Model;
using Tronzelas.Server.Model.Cryptography;
using Tronzelas.Server.Model.Sms;
using Tronzelas.Server.Repository.Cliente;
using Tronzelas.Server.Repository.RedefinicaoSenha;
using Tronzelas.Server.Service.Cliente;
using Tronzelas.Server.Service.Sms;

namespace Tronzelas.Server.Service.RedefinicaoSenha;

public class RedefinicaoSenhaService(IRedefinicaoSenhaRepository Repository, ISMS isms,
IClienteRepository clienteRepository) : IRedefinicaoSenhaService
{
    private readonly IRedefinicaoSenhaRepository _repository = Repository;
    private readonly IClienteRepository _clienteRepository = clienteRepository;
    private readonly ISMS ISMS = isms;

    public async Task<string> GuardarCodigo(int clienteFk)
    {
        if (clienteFk <= 0) return "Erro: Cliente inválido.";
        var cliente = await _clienteRepository.BuscarCliente(new ClienteModel { Id = clienteFk });
        if (cliente == null) return "Erro: Cliente não encontrado.";

        var codigo = CodigoRedefinicao.GerarCodigoRedefinicao();
        var codigoHash = CodigoRedefinicao.HashearCodigoRedefinicao(codigo);

        var redefinicaoSenha = new RedefinicaoSenhaModel
        {
            ClienteFk = clienteFk,
            CodigoHash = codigoHash,
            CriadoEm = DateTime.UtcNow,
            ExpiraEm = DateTime.UtcNow.AddMinutes(30), // Código expira em 30 minutos
            Tentativas = 0,
            FoiUsado = false
        };
        var response = await _repository.GuardarCodigo(redefinicaoSenha);
        var mensagem = new Mensagem
        {
            PhoneNumber = cliente.Telefone,
            MessageBody = "Seu código de redefinição de senha é: " + codigo + ".\n" +
                            "Por favor, não compartilhe este código com ninguém."
        };
        var sms = new EnviarMensagem
        {
            Mensagem = mensagem
        };

        var i = await ISMS.EnviarSMS(sms);
        if (i is null) return "Erro: Não foi possível enviar o SMS. Tente novamente mais tarde.";

        var smsresp = new SMSResponse
        {
            Sucesso = i.Sucesso,
            Mensagem = i.Mensagem
        };
        return !smsresp.Sucesso && response.Contains("Sucesso") ? "Sucesso: Código de redefinição de senha guardado com sucesso!" : 
            "Erro: Não foi possível guardar o código de redefinição de senha.";
    }
    public Task<string> VerificarCodigo(RedefinicaoSenhaDTO redefinicaoSenha)
    {
        if (redefinicaoSenha == null) return Task.FromResult("Erro: Dados de redefinição de senha inválidos.");
        if (redefinicaoSenha.RedefinicaoClienteFk <= 0) return Task.FromResult("Erro: Cliente inválido.");
        if (string.IsNullOrEmpty(redefinicaoSenha.RedefinicaoCodigoHash)
        || redefinicaoSenha.RedefinicaoCodigoHash.Length != 6)
            return Task.FromResult("Erro: Código de redefinição de senha inválido.");
        var redefinicao = new RedefinicaoSenhaModel
        {
            ClienteFk = redefinicaoSenha.RedefinicaoClienteFk,
            CodigoHash = redefinicaoSenha.RedefinicaoCodigoHash,
            CriadoEm = redefinicaoSenha.RedefinicaoCriadoEm,
            ExpiraEm = redefinicaoSenha.RedefinicaoExpiraEm,
            Tentativas = redefinicaoSenha.RedefinicaoTentativas,
            FoiUsado = redefinicaoSenha.RedefinicaoFoiUsado
        };
        return _repository.VerificarCodigo(redefinicao);
    }

    public Task<string> LimparCodigos()
    {
        return _repository.LimparCodigos();
    }

}
