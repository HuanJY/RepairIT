using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Services;

 
public interface IVenteService
{
 
    Task<List<Vente>> ListerAsync(DateTime? debut, DateTime? fin);

 
    Task<Vente?> ObtenirParIdAsync(int id);

     
    Task<ResultatVente> EnregistrerAsync(VenteCreationDto dto);

    
    Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync(DateTime? debut, DateTime? fin);

     
    Task<List<TopProduitDto>> ObtenirTopProduitsAsync(int nombre, DateTime? debut, DateTime? fin);

 
    Task<StatistiquesVentesDto> CalculerStatistiquesAsync(DateTime? debut, DateTime? fin);

 
    Task<string> ExporterChiffreAffairesCsvAsync(DateTime? debut, DateTime? fin);
    Task<string> ExporterTopProduitsCsvAsync(int nombre, DateTime? debut, DateTime? fin);

    Task<TableauDeBordDto> ObtenirTableauDeBordAsync(DateTime? debut, DateTime? fin);
}
