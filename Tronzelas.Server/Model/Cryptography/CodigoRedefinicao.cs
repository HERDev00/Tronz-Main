using System;
using System.Security.Cryptography;
using System.Text;
namespace Tronzelas.Server.Model.Cryptography;

public static class CodigoRedefinicao
{
public static string GerarCodigoRedefinicao()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(4);
        uint numericValue = BitConverter.ToUInt32(randomBytes);
        return (numericValue % 1_000_000).ToString("D6");
    }

    public static string HashearCodigoRedefinicao(string codigo)
    {
        using var sha256 = SHA256.Create();
        byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(codigo));
        return Convert.ToBase64String(hashBytes);
    }

    public static bool VerificarCodigo(string providedCode, string storedHash)
    {
        string providedHash = HashearCodigoRedefinicao(providedCode);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(providedHash),
            Encoding.UTF8.GetBytes(storedHash)
        );
    }

}
