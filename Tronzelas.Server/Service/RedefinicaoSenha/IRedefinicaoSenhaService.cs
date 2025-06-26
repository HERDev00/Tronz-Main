using System;
using Tronzelas.Client.DTO;

namespace Tronzelas.Server.Service.RedefinicaoSenha;

public interface IRedefinicaoSenhaService
{
    Task<string> GuardarCodigo(int clienteFk);
    Task<string> VerificarCodigo(RedefinicaoSenhaDTO redefinicaoSenha);
    Task<string> LimparCodigos();
}   
