using System;

namespace Tronzelas.Server.Model;

public class LanceModelResponse
{
    public LanceModel Lance { get; set; } = new LanceModel();
    public ClienteModel Cliente { get; set; } = new ClienteModel();
    public LeilaoModel Leilao { get; set; } = new LeilaoModel();

}
