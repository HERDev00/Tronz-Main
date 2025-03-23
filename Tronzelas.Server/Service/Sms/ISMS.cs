using System;
using Tronzelas.Server.Model.Sms;

namespace Tronzelas.Server.Service.Sms;

public interface ISMS
{

    Task<SMSResponse?> EnviarSMS(EnviarMensagem mensagem);

}
