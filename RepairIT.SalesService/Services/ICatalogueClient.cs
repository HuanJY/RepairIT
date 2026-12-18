using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Services;
public interface ICatalogueClient
{
    Task<Ordinateur?> ObtenirOrdinateurAsync(int id);

    Task<bool> MettreAJourOrdinateurAsync(Ordinateur ordinateur);
}
