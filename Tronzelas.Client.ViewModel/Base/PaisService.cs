using System;

namespace Tronzelas.Client.ViewModel.Base;

public static class PaisService
{
    public static IReadOnlyList<Pais> Paises { get; } = new List<Pais>
    {
        // Angola e vizinhos imediatos
       new("Angola", "+244"),
       new("República Democrática do Congo", "+243"),
       new("República do Congo", "+242"),
       new("Zâmbia", "+260"),
       new("Namíbia", "+264"),
        
        // Estados membros da SADC
       new("África do Sul", "+27"),
       new("Botsuana", "+267"),
       new("Zimbábue", "+263"),
       new("Moçambique", "+258"),
       new("Malawi", "+265"),
       new("Tanzânia", "+255"),
       new("Maurício", "+230"),
       new("Madagascar", "+261"),
       new("Essuatíni", "+268"),
       new("Seicheles", "+248"),
        
        // Grandes economias africanas
       new("Nigéria", "+234"),
       new("Egito", "+20"),
       new("Quênia", "+254"),
       new("Gana", "+233"),
       new("Costa do Marfim", "+225"),
        
        // Principais parceiros europeus
       new("Portugal", "+351"),
       new("França", "+33"),
       new("Reino Unido", "+44"),
       new("Alemanha", "+49"),
       new("Espanha", "+34"),
       new("Holanda", "+31"),
       new("Bélgica", "+32"),
       new("Suíça", "+41"),
       new("Itália", "+39"),
       new("Rússia", "+7"),
       new("Suécia", "+46"),
       new("Polônia", "+48"),
       new("Turquia", "+90"),
       new("Dinamarca", "+45"),
       new("Noruega", "+47"),
        
        // Parceiros globais estratégicos
       new("Estados Unidos", "+1"),
       new("Brasil", "+55"),
       new("China", "+86"),
       new("Índia", "+91"),
       new("Canadá", "+1"),
       new("Argentina", "+54"),
       new("México", "+52"),
       new("Chile", "+56"),
       new("Japão", "+81"),
       new("Coreia do Sul", "+82"),
       new("Emirados Árabes Unidos", "+971"),
       new("Arábia Saudita", "+966"),
       new("Austrália", "+61"),
       new("Singapura", "+65"),
       new("Tailândia", "+66")
}.AsReadOnly();
}

