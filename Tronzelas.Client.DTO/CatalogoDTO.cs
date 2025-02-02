using System;

namespace Tronzelas.Client.DTO;

public class CatalogoDTO
{
public  int CatalogoId { get; set; }
    public string CatalogoTitulo { get; set;} = string.Empty; 
    public FotoDTO CatalogoImagem { get; set; } = new FotoDTO(); 
    // public string CatalogoImagem { get; set; } = string.Empty;
    public DateTime CatalogoData { get; set; }
    public string CatalogoDescricao { get; set; } = string.Empty;
    public List<LoteDTO> Lotes {get; set;} = new();
}
