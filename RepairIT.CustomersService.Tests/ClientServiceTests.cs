using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.CustomersService.Data;
using RepairIT.CustomersService.Services;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Tests;

// Tests unitaires du service des clients (base InMemory recréée pour chaque test)
public class ClientServiceTests
{
    private readonly CustomersContext _context;
    private readonly ClientService _service;

    public ClientServiceTests()
    {
        var options = new DbContextOptionsBuilder<CustomersContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new CustomersContext(options);
        _service = new ClientService(_context, NullLogger<ClientService>.Instance);
    }

    private static Client CreerClient(string nom = "Martin", string? email = "alice@repairit.fr")
    {
        return new Client
        {
            Nom = nom,
            Prenom = "Alice",
            Telephone = "0601020304",
            Email = email,
            AdressePostale = "1 rue de Paris"
        };
    }

    [Fact]
    public async Task AjouterAsync_ClientValide_GenereIdEtDateEtNettoieLesChamps()
    {
        var cree = await _service.AjouterAsync(CreerClient("  Martin  ", "  Alice@RepairIT.fr "));

        Assert.True(cree.Id > 0);
        Assert.NotEqual(default, cree.DateCreation);
        Assert.Equal("Martin", cree.Nom);
        Assert.Equal("alice@repairit.fr", cree.Email);
    }

    [Fact]
    public async Task AjouterAsync_EmailVide_EstEnregistreCommeNull()
    {
        var cree = await _service.AjouterAsync(CreerClient(email: "   "));

        Assert.Null(cree.Email);
    }

    [Fact]
    public async Task ListerAsync_PlusieursClients_TriesParNom()
    {
        await _service.AjouterAsync(CreerClient("Durand"));
        await _service.AjouterAsync(CreerClient("Bernard"));

        var liste = await _service.ListerAsync();

        Assert.Equal(new[] { "Bernard", "Durand" }, liste.Select(c => c.Nom));
    }

    [Fact]
    public async Task MettreAJourAsync_ClientExistant_ModifieLesInformations()
    {
        var cree = await _service.AjouterAsync(CreerClient());
        var modifie = CreerClient("Dupont");
        modifie.Telephone = "0709080706";

        var resultat = await _service.MettreAJourAsync(cree.Id, modifie);

        var enBase = await _service.ObtenirParIdAsync(cree.Id);
        Assert.True(resultat);
        Assert.Equal("Dupont", enBase!.Nom);
        Assert.Equal("0709080706", enBase.Telephone);
    }

    [Fact]
    public async Task MettreAJourAsync_ClientInexistant_RetourneFalse()
    {
        Assert.False(await _service.MettreAJourAsync(42, CreerClient()));
    }

    [Fact]
    public async Task Initialiser_BaseVide_AjouteLeJeuDeDonneesUneSeuleFois()
    {
        CustomersDbInitializer.Initialiser(_context, NullLogger.Instance);
        CustomersDbInitializer.Initialiser(_context, NullLogger.Instance);

        Assert.Equal(4, await _context.Clients.CountAsync());
    }

    [Fact]
    public async Task Initialiser_JeuDeDonneesDesactive_LaisseLaBaseVide()
    {
        CustomersDbInitializer.Initialiser(_context, NullLogger.Instance, chargerJeuDeDonnees: false);

        Assert.Empty(await _context.Clients.ToListAsync());
    }

    [Fact]
    public async Task ExporterCsvAsync_ValeurAvecPointVirgule_EstEntreGuillemets()
    {
        var client = CreerClient();
        client.AdressePostale = "1 rue de Paris; Bât. B";
        await _service.AjouterAsync(client);

        var lignes = (await _service.ExporterCsvAsync()).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("Id;Nom;Prenom;Telephone;Email;AdressePostale;DateCreation", lignes[0]);
        Assert.Equal(2, lignes.Length);
        Assert.Contains("\"1 rue de Paris; Bât. B\"", lignes[1]);
    }
}
