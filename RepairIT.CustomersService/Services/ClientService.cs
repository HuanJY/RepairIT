using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.CustomersService.Data;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Services;

public class ClientService : IClientService
{
    private readonly CustomersContext _context;
    private readonly ILogger<ClientService> _logger;

    public ClientService(CustomersContext context, ILogger<ClientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Client>> ListerAsync()
    {
        _logger.LogDebug("Liste des clients demandée");
        return await _context.Clients
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .ToListAsync();
    }

    public async Task<Client?> ObtenirParIdAsync(int id)
    {
        _logger.LogDebug("Recherche du client {Id}", id);
        return await _context.Clients.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Client> AjouterAsync(Client client)
    {
        client.Id = 0;
        client.DateCreation = DateTime.UtcNow;
        Nettoyer(client);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Client ajouté : {Prenom} {Nom} (Id {Id})", client.Prenom, client.Nom, client.Id);
        return client;
    }

    public async Task<bool> MettreAJourAsync(int id, Client modifie)
    {
        var existant = await ObtenirParIdAsync(id);
        if (existant == null)
            return false;

        Nettoyer(modifie);
        existant.Nom = modifie.Nom;
        existant.Prenom = modifie.Prenom;
        existant.Telephone = modifie.Telephone;
        existant.Email = modifie.Email;
        existant.AdressePostale = modifie.AdressePostale;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Client modifié : Id {Id}", id);
        return true;
    }

    public async Task<string> ExporterCsvAsync()
    {
        var clients = await ListerAsync();

        var csv = new StringBuilder();
        csv.AppendLine("Id;Nom;Prenom;Telephone;Email;AdressePostale;DateCreation");
        foreach (var c in clients)
        {
            csv.AppendLine(string.Join(";",
                c.Id,
                Echapper(c.Nom),
                Echapper(c.Prenom),
                Echapper(c.Telephone),
                Echapper(c.Email),
                Echapper(c.AdressePostale),
                c.DateCreation.ToString("yyyy-MM-dd")));
        }

        _logger.LogInformation("Export CSV de {Nombre} client(s)", clients.Count);
        return csv.ToString();
    }

    private static void Nettoyer(Client client)
    {
        client.Nom = client.Nom.Trim();
        client.Prenom = client.Prenom.Trim();
        client.Telephone = client.Telephone.Trim();
        client.AdressePostale = client.AdressePostale.Trim();
        client.Email = string.IsNullOrWhiteSpace(client.Email) ? null : client.Email.Trim().ToLower();
    }

    private static string Echapper(string? valeur)
    {
        if (string.IsNullOrEmpty(valeur))
            return string.Empty;

        if (valeur.Contains(';') || valeur.Contains('"') || valeur.Contains('\n'))
            return $"\"{valeur.Replace("\"", "\"\"")}\"";

        return valeur;
    }
}
