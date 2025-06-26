using System;
using Tronzelas.Server.Model;

namespace Tronzelas.Server.Repository.RedefinicaoSenha;

public interface IRedefinicaoSenhaRepository
{
    Task<string> GuardarCodigo(RedefinicaoSenhaModel redefinicaoSenha);
    Task<string> VerificarCodigo(RedefinicaoSenhaModel redefinicaoSenha);
    Task<string> LimparCodigos();
}
