using System.Net.Http.Json;
using ClientModele = RepairIT.Shared.Modeles.Client;

namespace RepairIT.Client.Services;

public class ClientApiService : IClientApiService
{
    private const string Route = "api/clients";
    private readonly HttpClient _httpClient;

    public ClientApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string UrlExport => new Uri(_httpClient.BaseAddress!, $"{Route}/export").ToString();

    public async Task<List<ClientModele>> ListerAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ClientModele>>(Route) ?? [];
    }

    public async Task<bool> AjouterAsync(ClientModele client)
    {
        var reponse = await _httpClient.PostAsJsonAsync(Route, client);
        return reponse.IsSuccessStatusCode;
    }

    public async Task<bool> MettreAJourAsync(ClientModele client)
    {
        var reponse = await _httpClient.PutAsJsonAsync($"{Route}/{client.Id}", client);
        return reponse.IsSuccessStatusCode;
    }
}
