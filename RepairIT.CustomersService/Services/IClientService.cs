using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Services;

public interface IClientService
{
    Task<List<Client>> ListerAsync();

    Task<Client?> ObtenirParIdAsync(int id);

    Task<Client> AjouterAsync(Client client);

    Task<bool> MettreAJourAsync(int id, Client modifie);

    Task<string> ExporterCsvAsync();
}
