using System;

namespace Tronzelas.Client.ViewModel.Base;


using System;
using System.Text.RegularExpressions;

public static class ValidadorBI
{
    /// <summary>
    /// Valida a estrutura do NIF de um cidadão angolano de acordo com as especificações da AGT.
    /// </summary>
    /// <param name="entrada">String bruta do NIF (pode conter espaços ou hífens)</param>
    /// <returns>Verdadeiro se o formato for válido, falso caso contrário</returns>
    public static bool ValidarBI(string entrada)
    {
        // Passo 1: Normalizar entrada (remover caracteres não alfanuméricos)
        string nif = Regex.Replace(entrada ?? "", "[^A-Z0-9]", "", RegexOptions.IgnoreCase).ToUpper();

        // Passo 2: Validar comprimento total
        if (nif.Length != 14)
            return false;

        string parteNumerica = nif.Substring(0, 9);   // Posições 1-9 (dígitos)
        string parteAlfabetica = nif.Substring(9, 2);   // Posições 10-11 (letras)
        string digitosVersao = nif.Substring(11, 2);    // Posições 12-13 (dígitos)
        char digitoControle = nif[13];                  // Posição 14 (dígito de controle)

        // Verificar segmentos numéricos, o comprimento e se contém apenas dígitos (1-9, 12-14)
        if (!Regex.IsMatch(parteNumerica + digitosVersao + digitoControle, @"^\d{12}$"))
            return false;

        // Verificar segmento alfabético, o comprimento e se contém apenas letras (10-11)
        if (!Regex.IsMatch(parteAlfabetica, "^[A-Z]{2}$"))
            return false;

        return true; // Todas as verificações estruturais passaram
    }
    
}
