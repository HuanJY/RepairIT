using System.Net.Http.Json;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;

namespace RepairIT.Client.Services;

public class VenteApiService : IVenteApiService
{
    private const string Route = "api/ventes";
    private readonly HttpClient _httpClient;

    public VenteApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Vente>> ListerAsync(DateTime? debut, DateTime? fin)
    {
        return await _httpClient.GetFromJsonAsync<List<Vente>>(Route + Periode(debut, fin)) ?? [];
    }

    public async Task<string?> EnregistrerAsync(VenteCreationDto dto)
    {
        var reponse = await _httpClient.PostAsJsonAsync(Route, dto);
        if (reponse.IsSuccessStatusCode)
            return null;

         
        var message = await reponse.Content.ReadAsStringAsync();
        return string.IsNullOrWhiteSpace(message) || message.TrimStart().StartsWith('{')
            ? "L'enregistrement de la vente a échoué."
            : message.Trim('"');
    }

    public async Task<ChiffreAffairesDto> ObtenirChiffreAffairesAsync(DateTime? debut, DateTime? fin)
    {
        return await _httpClient.GetFromJsonAsync<ChiffreAffairesDto>($"{Route}/chiffre-affaires{Periode(debut, fin)}")
            ?? new ChiffreAffairesDto();
    }

    public async Task<List<TopProduitDto>> ObtenirTopProduitsAsync(int nombre, DateTime? debut, DateTime? fin)
    {
        return await _httpClient.GetFromJsonAsync<List<TopProduitDto>>($"{Route}/top-produits{Periode(debut, fin, nombre)}") ?? [];
    }

    public async Task<StatistiquesVentesDto> ObtenirStatistiquesAsync(DateTime? debut, DateTime? fin)
    {
        return await _httpClient.GetFromJsonAsync<StatistiquesVentesDto>($"{Route}/statistiques{Periode(debut, fin)}")
            ?? new StatistiquesVentesDto();
    }

    public string UrlExportChiffreAffaires(DateTime? debut, DateTime? fin)
    {
        return new Uri(_httpClient.BaseAddress!, $"{Route}/chiffre-affaires/export{Periode(debut, fin)}").ToString();
    }

    public string UrlExportTopProduits(int nombre, DateTime? debut, DateTime? fin)
    {
        return new Uri(_httpClient.BaseAddress!, $"{Route}/top-produits/export{Periode(debut, fin, nombre)}").ToString();
    }

    private static string Periode(DateTime? debut, DateTime? fin, int? nombre = null)
    {
        var parametres = new List<string>();
        if (debut.HasValue) parametres.Add($"debut={debut.Value:yyyy-MM-dd}");
        if (fin.HasValue) parametres.Add($"fin={fin.Value:yyyy-MM-dd}");
        if (nombre.HasValue) parametres.Add($"nombre={nombre.Value}");

        return parametres.Count == 0 ? string.Empty : "?" + string.Join("&", parametres);
    }

    public async Task<TableauDeBordDto> ObtenirTableauDeBordAsync(DateTime? debut, DateTime? fin)
    {
        return await _httpClient.GetFromJsonAsync<TableauDeBordDto>($"{Route}/tableau-de-bord{Periode(debut, fin)}")
            ?? new TableauDeBordDto();
    }
}