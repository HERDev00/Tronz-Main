using System;

namespace Tronzelas.Client.ViewModel.Base;

// Country.cs
// Pais.cs
/// <summary>Representa um país com informações relevantes</summary>
public class Pais
{
    public string Nome { get; }
    public string CodigoTelefonico { get; }
    
    public Pais(string nome, string codigoTelefonico) 
    {
        Nome = nome;
        CodigoTelefonico = codigoTelefonico;
    }
}
