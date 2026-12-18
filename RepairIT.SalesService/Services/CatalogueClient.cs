using System.Net;
using System.Net.Http.Json;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Services;

public class CatalogueClient : ICatalogueClient
{
    private const string Route = "api/ordinateurs";
    private readonly HttpClient _httpClient;

    public CatalogueClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Ordinateur?> ObtenirOrdinateurAsync(int id)
    {
        var reponse = await _httpClient.GetAsync($"{Route}/{id}");
        if (reponse.StatusCode == HttpStatusCode.NotFound)
            return null;

        reponse.EnsureSuccessStatusCode();
        return await reponse.Content.ReadFromJsonAsync<Ordinateur>();
    }

    public async Task<bool> MettreAJourOrdinateurAsync(Ordinateur ordinateur)
    {
        var reponse = await _httpClient.PutAsJsonAsync($"{Route}/{ordinateur.Id}", ordinateur);
        return reponse.IsSuccessStatusCode;
    }
}
