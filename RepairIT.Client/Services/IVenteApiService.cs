using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;

namespace RepairIT.Client.Services;

 
public interface IVenteApiService
{
    Task<List<Vente>> ListerAsync(DateTime? debut, DateTime? fin);

    Task<string?> EnregistrerAsync(VenteCreationDto dto);
     
    Task<ChiffreAffairesDto> ObtenirChiffreAffairesAsync(DateTime? debut, DateTime? fin);
    Task<List<TopProduitDto>> ObtenirTopProduitsAsync(int nombre, DateTime? debut, DateTime? fin);
    Task<StatistiquesVentesDto> ObtenirStatistiquesAsync(DateTime? debut, DateTime? fin);

    string UrlExportChiffreAffaires(DateTime? debut, DateTime? fin);
    string UrlExportTopProduits(int nombre, DateTime? debut, DateTime? fin);
    Task<TableauDeBordDto> ObtenirTableauDeBordAsync(DateTime? debut, DateTime? fin);
}
