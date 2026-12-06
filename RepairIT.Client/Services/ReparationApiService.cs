using System.Net;
using System.Net.Http.Json;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.Client.Services;

public class ReparationApiService : IReparationApiService
{
    private const string Route = "api/reparations";
    private readonly HttpClient _httpClient;

    public ReparationApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Reparation>> ListerAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Reparation>>(Route) ?? [];
    }

    public async Task<bool> EnregistrerAsync(ReparationCreationDto dto)
    {
        var reponse = await _httpClient.PostAsJsonAsync(Route, dto);
        return reponse.IsSuccessStatusCode;
    }

    public async Task<string?> ChangerStatutAsync(int id, StatutReparation statut)
    {
        var reponse = await _httpClient.PutAsJsonAsync($"{Route}/{id}/statut", new ChangementStatutDto { Statut = statut });
        return await LireErreurAsync(reponse);
    }

    public async Task<string?> CloturerAsync(int id, decimal montant)
    {
        var reponse = await _httpClient.PutAsJsonAsync($"{Route}/{id}/cloture", new ClotureReparationDto { Montant = montant });
        return await LireErreurAsync(reponse);
    }

    private static async Task<string?> LireErreurAsync(HttpResponseMessage reponse)
    {
        if (reponse.IsSuccessStatusCode)
            return null;

        if (reponse.StatusCode == HttpStatusCode.Conflict)
            return await reponse.Content.ReadAsStringAsync();

        return "L'opération a échoué.";
    }
}
