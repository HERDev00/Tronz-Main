using System;
using Microsoft.AspNetCore.Http;

namespace Tronzelas.Client.DTO;

public class ClienteDTO
{
    public  int ClienteId {get; set;}
    public string ClienteNome {get; set;} = string.Empty; 
    public string ClienteEmail {get; set;} = string.Empty;
    public string ClienteTelefone {get; set;} = string.Empty;
    public string ClienteAvatar {get; set;} = string.Empty;
    public string ClienteSenha {get; set;} = string.Empty;
    public string ClienteBI {get; set;} = string.Empty;
    public string ClientePais {get; set;}= string.Empty;
    public string ClienteImgbifront {get; set;} = string.Empty;
    public string ClienteImgbiback {get; set;} = string.Empty; 
    public string ClienteImgrosto { get; set; } = string.Empty;
    public string ClienteEstadoconta {get; set;} = string.Empty;
    public IFormFile? Avatar {get; set;}
   
}
