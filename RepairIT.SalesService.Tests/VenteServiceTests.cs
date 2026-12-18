using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Tests;

// Tests unitaires du service des ventes : base InMemory recréée pour chaque test, catalogue simulé (Moq)
public class VenteServiceTests
{
    private readonly SalesContext _context;
    private readonly Mock<ICatalogueClient> _catalogueMock = new();
    private readonly VenteService _service;

    public VenteServiceTests()
    {
        var options = new DbContextOptionsBuilder<SalesContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SalesContext(options);
        _service = CreerService();
    }

    private VenteService CreerService(TableauDeBordOptions? options = null)
    {
        return new VenteService(_context, _catalogueMock.Object,
            NullLogger<VenteService>.Instance, Options.Create(options ?? new TableauDeBordOptions()));
    }

    private static DateTime Date(int mois, int jour) => new(2026, mois, jour, 12, 0, 0, DateTimeKind.Utc);

    private static string[] Lignes(string csv) => csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

    private async Task AjouterVenteAsync(DateTime date, int ordinateurId = 1, int quantite = 1,
        decimal prixUnitaire = 100m, int clientId = 1, string nom = "Dell XPS 13")
    {
        _context.Ventes.Add(new Vente
        {
            DateVente = date,
            OrdinateurId = ordinateurId,
            NomOrdinateur = nom,
            Quantite = quantite,
            PrixUnitaire = prixUnitaire,
            Montant = prixUnitaire * quantite,
            ClientId = clientId,
            UtilisateurId = 1
        });
        await _context.SaveChangesAsync();
    }

    private void CatalogueContient(int stock)
    {
        _catalogueMock.Setup(c => c.ObtenirOrdinateurAsync(1))
            .ReturnsAsync(new Ordinateur { Id = 1, Marque = "Dell", Nom = "XPS 13", Prix = 1299m, Stock = stock });
        _catalogueMock.Setup(c => c.MettreAJourOrdinateurAsync(It.IsAny<Ordinateur>())).ReturnsAsync(true);
    }

    private static VenteCreationDto Demande(int quantite) =>
        new() { OrdinateurId = 1, ClientId = 1, UtilisateurId = 1, Quantite = quantite };

    [Fact]
    public async Task Initialiser_BaseVide_AjouteLeJeuDeDonneesUneSeuleFois()
    {
        SalesDbInitializer.Initialiser(_context, NullLogger.Instance);
        SalesDbInitializer.Initialiser(_context, NullLogger.Instance);

        Assert.Equal(8, await _context.Ventes.CountAsync());
    }

    [Fact]
    public async Task Initialiser_JeuDeDonneesDesactive_LaisseLaBaseVide()
    {
        SalesDbInitializer.Initialiser(_context, NullLogger.Instance, chargerJeuDeDonnees: false);

        Assert.Empty(await _context.Ventes.ToListAsync());
    }

    [Fact]
    public async Task EnregistrerAsync_StockSuffisant_CalculeLeMontantEtDecrementeLeStock()
    {
        CatalogueContient(stock: 4);

        var resultat = await _service.EnregistrerAsync(Demande(quantite: 2));

        Assert.Equal(StatutEnregistrementVente.Reussi, resultat.Statut);
        Assert.Equal(2598m, resultat.Vente!.Montant);
        Assert.Equal("Dell XPS 13", resultat.Vente.NomOrdinateur);
        _catalogueMock.Verify(c => c.MettreAJourOrdinateurAsync(It.Is<Ordinateur>(o => o.Stock == 2)), Times.Once);
    }

    [Fact]
    public async Task EnregistrerAsync_OrdinateurInconnu_EstRefuseeSansRienEnregistrer()
    {
        _catalogueMock.Setup(c => c.ObtenirOrdinateurAsync(1)).ReturnsAsync((Ordinateur?)null);

        var resultat = await _service.EnregistrerAsync(Demande(quantite: 1));

        Assert.Equal(StatutEnregistrementVente.OrdinateurIntrouvable, resultat.Statut);
        Assert.Empty(await _context.Ventes.ToListAsync());
    }

    [Fact]
    public async Task EnregistrerAsync_StockInsuffisant_NeModifiePasLeCatalogue()
    {
        CatalogueContient(stock: 1);

        var resultat = await _service.EnregistrerAsync(Demande(quantite: 2));

        Assert.Equal(StatutEnregistrementVente.StockInsuffisant, resultat.Statut);
        _catalogueMock.Verify(c => c.MettreAJourOrdinateurAsync(It.IsAny<Ordinateur>()), Times.Never);
    }

    [Fact]
    public async Task EnregistrerAsync_CatalogueInjoignable_RetourneCatalogueIndisponible()
    {
        _catalogueMock.Setup(c => c.ObtenirOrdinateurAsync(1)).ThrowsAsync(new HttpRequestException());

        var resultat = await _service.EnregistrerAsync(Demande(quantite: 1));

        Assert.Equal(StatutEnregistrementVente.CatalogueIndisponible, resultat.Statut);
        Assert.Empty(await _context.Ventes.ToListAsync());
    }

    [Fact]
    public async Task ListerAsync_AvecPeriode_FiltreInclutLeJourDeFinEtTriePlusRecentesEnPremier()
    {
        await AjouterVenteAsync(Date(1, 10));
        await AjouterVenteAsync(Date(2, 10));
        await AjouterVenteAsync(Date(3, 15));
        await AjouterVenteAsync(Date(3, 16));

        var ventes = await _service.ListerAsync(new DateTime(2026, 2, 1), new DateTime(2026, 3, 15));

        Assert.Equal(new[] { 3, 2 }, ventes.Select(v => v.Id));
    }

    [Fact]
    public async Task CalculerChiffreAffairesAsync_GroupeParMoisEtCumule()
    {
        await AjouterVenteAsync(Date(1, 5), prixUnitaire: 1000m);
        await AjouterVenteAsync(Date(1, 20), prixUnitaire: 500m);
        await AjouterVenteAsync(Date(2, 3), prixUnitaire: 200m);

        var chiffreAffaires = await _service.CalculerChiffreAffairesAsync(null, null);

        Assert.Equal(1700m, chiffreAffaires.Total);
        Assert.Equal(3, chiffreAffaires.NombreVentes);
        Assert.Equal(2, chiffreAffaires.ParMois.Count);
        Assert.Equal(1500m, chiffreAffaires.ParMois[0].Total);
        Assert.Equal(2, chiffreAffaires.ParMois[0].NombreVentes);
        Assert.Equal(200m, chiffreAffaires.ParMois[1].Total);
    }

    [Fact]
    public async Task ObtenirTopProduitsAsync_ClasseParQuantiteVendueEtLimiteLeNombre()
    {
        await AjouterVenteAsync(Date(1, 1), ordinateurId: 1, quantite: 1);
        await AjouterVenteAsync(Date(1, 2), ordinateurId: 1, quantite: 1);
        await AjouterVenteAsync(Date(1, 3), ordinateurId: 2, quantite: 5, nom: "Lenovo ThinkPad T14");
        await AjouterVenteAsync(Date(1, 4), ordinateurId: 3, quantite: 1, nom: "Apple MacBook Air M3");

        var top = await _service.ObtenirTopProduitsAsync(2, null, null);

        Assert.Equal(new[] { 2, 1 }, top.Select(p => p.OrdinateurId));
        Assert.Equal(2, top[1].QuantiteVendue);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_SansVente_RetourneDesStatistiquesVides()
    {
        var statistiques = await _service.CalculerStatistiquesAsync(null, null);

        Assert.Equal(0, statistiques.NombreVentes);
        Assert.Equal(0m, statistiques.PanierMoyen);
        Assert.Null(statistiques.PremiereVente);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_AvecVentes_CalculePanierMoyenEtNombreDeClients()
    {
        await AjouterVenteAsync(Date(1, 1), prixUnitaire: 100m, clientId: 1);
        await AjouterVenteAsync(Date(2, 1), prixUnitaire: 300m, clientId: 1);
        await AjouterVenteAsync(Date(3, 1), prixUnitaire: 200m, clientId: 2);

        var statistiques = await _service.CalculerStatistiquesAsync(null, null);

        Assert.Equal(3, statistiques.NombreVentes);
        Assert.Equal(600m, statistiques.ChiffreAffaires);
        Assert.Equal(200m, statistiques.PanierMoyen);
        Assert.Equal(2, statistiques.NombreClients);
        Assert.Equal(Date(1, 1), statistiques.PremiereVente);
        Assert.Equal(Date(3, 1), statistiques.DerniereVente);
    }

    [Fact]
    public async Task ObtenirTableauDeBordAsync_ReunitStatistiquesTopEtDernieresVentes()
    {
        var service = CreerService(new TableauDeBordOptions { TailleTopProduits = 1, NombreDernieresVentes = 2 });
        await AjouterVenteAsync(Date(1, 1), ordinateurId: 1, quantite: 3, prixUnitaire: 100m);
        await AjouterVenteAsync(Date(2, 1), ordinateurId: 2, quantite: 1, prixUnitaire: 200m);
        await AjouterVenteAsync(Date(3, 1), ordinateurId: 2, quantite: 1, prixUnitaire: 200m);

        var tableau = await service.ObtenirTableauDeBordAsync(null, null);

        Assert.Equal(3, tableau.Statistiques.NombreVentes);
        Assert.Equal(700m, tableau.Statistiques.ChiffreAffaires);
        Assert.Equal(3, tableau.ChiffreAffairesParMois.Count);
        Assert.Equal(1, Assert.Single(tableau.TopProduits).OrdinateurId);
        Assert.Equal(new[] { 3, 2 }, tableau.DernieresVentes.Select(v => v.Id));
    }

    [Fact]
    public async Task ExporterChiffreAffairesCsvAsync_AjouteUneLigneTotal()
    {
        await AjouterVenteAsync(Date(1, 1));
        await AjouterVenteAsync(Date(2, 1));

        var lignes = Lignes(await _service.ExporterChiffreAffairesCsvAsync(null, null));

        Assert.Equal("Annee;Mois;NombreVentes;ChiffreAffaires", lignes[0]);
        Assert.Equal(4, lignes.Length);
        Assert.StartsWith("Total;;2;", lignes[3]);
    }

    [Fact]
    public async Task ExporterTopProduitsCsvAsync_RemplaceLePointVirguleDuNom()
    {
        await AjouterVenteAsync(Date(1, 1), nom: "Dell; XPS");

        var lignes = Lignes(await _service.ExporterTopProduitsCsvAsync(5, null, null));

        Assert.Equal("Rang;OrdinateurId;Ordinateur;QuantiteVendue;Montant", lignes[0]);
        Assert.StartsWith("1;1;Dell, XPS;1;", lignes[1]);
    }
}