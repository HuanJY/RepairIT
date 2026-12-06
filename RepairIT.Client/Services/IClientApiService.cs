using ClientModele = RepairIT.Shared.Modeles.Client;

namespace RepairIT.Client.Services;

public interface IClientApiService
{
    Task<List<ClientModele>> ListerAsync();
    Task<bool> AjouterAsync(ClientModele client);
    Task<bool> MettreAJourAsync(ClientModele client);

    string UrlExport { get; }
}
