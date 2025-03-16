using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO
{
    public class ClienteCadastrarDTO
    {
    public  int ClienteId {get; set;}
    public string ClienteNome {get; set;} = string.Empty; 
    public string ClienteEmail {get; set;} = string.Empty;
    public string ClienteTelefone {get; set;} = string.Empty;
    public string ClienteAvatar {get; set;} = string.Empty;
    public string ClienteSenha {get; set;} = string.Empty;
    public string ClienteBI {get; set;} = string.Empty;
    public string ClientePais {get; set;}= string.Empty;
    public IFormFile Imgbifront {get; set;} = null;
    public IFormFile Imgbiback {get; set;} = null;
    public IFormFile Imgrosto {get; set;} = null;
    public bool ClienteEstadoconta {get; set;} = true;
    }
}