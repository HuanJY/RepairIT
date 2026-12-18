namespace RepairIT.Shared.Dtos;

public class ChiffreAffairesDto
{
    public DateTime? Debut { get; set; }
    public DateTime? Fin { get; set; }

    public decimal Total { get; set; }

    public int NombreVentes { get; set; }

    public List<ChiffreAffairesMoisDto> ParMois { get; set; } = [];
    
}