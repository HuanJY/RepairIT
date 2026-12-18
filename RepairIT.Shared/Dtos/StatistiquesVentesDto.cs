namespace RepairIT.Shared.Dtos;

public class StatistiquesVentesDto
{
    public int NombreVentes { get; set; }
    public int QuantiteVendue { get; set; }
    public decimal ChiffreAffaires { get; set; }
 
    public decimal PanierMoyen { get; set; }
 
    public int NombreClients { get; set; }

    public DateTime? PremiereVente { get; set; }
    public DateTime? DerniereVente { get; set; }
}
