using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.RepairService.Tests;

// Tests unitaires du service des réparations (base InMemory recréée pour chaque test)
public class ReparationServiceTests
{
    private readonly RepairContext _context;
    private readonly ReparationService _service;

    public ReparationServiceTests()
    {
        var options = new DbContextOptionsBuilder<RepairContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new RepairContext(options);
        _service = new ReparationService(_context, NullLogger<ReparationService>.Instance);
    }

    [Fact]
    public async Task Initialiser_BaseVide_AjouteLeJeuDeDonneesUneSeuleFois()
    {
        RepairDbInitializer.Initialiser(_context, NullLogger.Instance);
        RepairDbInitializer.Initialiser(_context, NullLogger.Instance);

        Assert.Equal(6, await _context.Reparations.CountAsync());
    }

    [Fact]
    public async Task Initialiser_JeuDeDonneesDesactive_LaisseLaBaseVide()
    {
        RepairDbInitializer.Initialiser(_context, NullLogger.Instance, chargerJeuDeDonnees: false);

        Assert.Empty(await _context.Reparations.ToListAsync());
    }

    private async Task<int> EnregistrerReparation()
    {
        var dto = new ReparationCreationDto { ClientId = 1, OrdinateurId = 2, UtilisateurId = 3, Type = TypeReparation.ChangementSsd };
        return (await _service.EnregistrerAsync(dto)).Id;
    }

    [Fact]
    public async Task EnregistrerAsync_NouvelleReparation_EstEnAttenteSansMontantNiCloture()
    {
        var id = await EnregistrerReparation();

        var reparation = await _service.ObtenirParIdAsync(id);
        Assert.Equal(StatutReparation.EnAttente, reparation!.Statut);
        Assert.Equal(0m, reparation.Montant);
        Assert.Null(reparation.DateCloture);
    }

    [Fact]
    public async Task CloturerAsync_ReparationEnCours_PasseATermineAvecMontantEtDate()
    {
        var id = await EnregistrerReparation();

        var resultat = await _service.CloturerAsync(id, 89.90m);

        var reparation = await _service.ObtenirParIdAsync(id);
        Assert.Equal(ResultatOperation.Reussi, resultat);
        Assert.Equal(StatutReparation.Termine, reparation!.Statut);
        Assert.Equal(89.90m, reparation.Montant);
        Assert.NotNull(reparation.DateCloture);
    }

    [Fact]
    public async Task CloturerAsync_DejaTerminee_EstRefusee()
    {
        var id = await EnregistrerReparation();
        await _service.CloturerAsync(id, 50m);

        Assert.Equal(ResultatOperation.Refuse, await _service.CloturerAsync(id, 99m));
    }

    [Fact]
    public async Task CloturerAsync_ReparationInexistante_RetourneIntrouvable()
    {
        Assert.Equal(ResultatOperation.Introuvable, await _service.CloturerAsync(42, 10m));
    }

    [Theory]
    [InlineData(StatutReparation.Diagnostic, ResultatOperation.Reussi)]
    [InlineData(StatutReparation.Annule, ResultatOperation.Reussi)]
    [InlineData(StatutReparation.Termine, ResultatOperation.Refuse)]
    [InlineData(StatutReparation.Livre, ResultatOperation.Refuse)]
    public async Task ChangerStatutAsync_DepuisEnAttente_RespecteLesTransitions(StatutReparation nouveau, ResultatOperation attendu)
    {
        var id = await EnregistrerReparation();

        Assert.Equal(attendu, await _service.ChangerStatutAsync(id, nouveau));
    }

    [Fact]
    public async Task ChangerStatutAsync_TermineeVersLivre_EstAutorise()
    {
        var id = await EnregistrerReparation();
        await _service.CloturerAsync(id, 50m);

        Assert.Equal(ResultatOperation.Reussi, await _service.ChangerStatutAsync(id, StatutReparation.Livre));
    }

    [Fact]
    public async Task ChangerStatutAsync_ReparationAnnulee_NePeutPlusChanger()
    {
        var id = await EnregistrerReparation();
        await _service.ChangerStatutAsync(id, StatutReparation.Annule);

        Assert.Equal(ResultatOperation.Refuse, await _service.ChangerStatutAsync(id, StatutReparation.EnCours));
    }
}
