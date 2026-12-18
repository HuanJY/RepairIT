using RepairIT.Shared.Modeles;

namespace RepairIT.Shared.Dtos;

public class TableauDeBordDto
{
    public DateTime? Debut { get; set; }
    public DateTime? Fin { get; set; }
    public StatistiquesVentesDto Statistiques { get; set; } = new();
    public List<ChiffreAffairesMoisDto> ChiffreAffairesParMois { get; set; } = [];
    public List<TopProduitDto> TopProduits { get; set; } = [];
    public List<Vente> DernieresVentes { get; set; } = [];
}