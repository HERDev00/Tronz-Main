using System;

namespace Tronzelas.Client.DTO;

public class NotificacaoDTO
{
        public int NotificacaoId { get; set; }
        public string NotificacaoMensagem {get; set;} = string.Empty; 
        public DateTime NotificacaoData {get; set;} 
        public string NotificacaoEmissor {get; set;} = string.Empty; 
        public string NotificacaoReceptor {get; set;}  = string.Empty; 
        public int NotificacaoFuncionarioFk {get; set;}
        public int NotificacaoClienteFk {get; set;}
}
