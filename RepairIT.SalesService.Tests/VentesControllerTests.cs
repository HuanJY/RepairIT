using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Tests;

// Tests unitaires du contrôleur : le service est remplacé par un mock (Moq)
public class VentesControllerTests
{
    private readonly Mock<IVenteService> _serviceMock = new();
    private readonly VentesController _controller;

    public VentesControllerTests()
    {
        _controller = new VentesController(_serviceMock.Object, NullLogger<VentesController>.Instance);
    }

    [Fact]
    public async Task ObtenirParId_VenteInexistante_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.ObtenirParIdAsync(42)).ReturnsAsync((Vente?)null);

        Assert.IsType<NotFoundResult>(await _controller.ObtenirParId(42));
    }

    [Fact]
    public async Task Enregistrer_Reussi_RetourneCreatedAvecLId()
    {
        _serviceMock.Setup(s => s.EnregistrerAsync(It.IsAny<VenteCreationDto>()))
            .ReturnsAsync(new ResultatVente(StatutEnregistrementVente.Reussi, new Vente { Id = 7 }));

        var created = Assert.IsType<CreatedAtActionResult>(await _controller.Enregistrer(new VenteCreationDto()));

        Assert.Equal(7, created.RouteValues!["id"]);
    }

    [Theory]
    [InlineData(StatutEnregistrementVente.OrdinateurIntrouvable, StatusCodes.Status400BadRequest)]
    [InlineData(StatutEnregistrementVente.StockInsuffisant, StatusCodes.Status409Conflict)]
    [InlineData(StatutEnregistrementVente.CatalogueIndisponible, StatusCodes.Status503ServiceUnavailable)]
    public async Task Enregistrer_Refus_TraduitLeStatutEnCodeHttp(StatutEnregistrementVente statut, int codeAttendu)
    {
        _serviceMock.Setup(s => s.EnregistrerAsync(It.IsAny<VenteCreationDto>())).ReturnsAsync(new ResultatVente(statut));

        var reponse = await _controller.Enregistrer(new VenteCreationDto());

        Assert.Equal(codeAttendu, Assert.IsAssignableFrom<ObjectResult>(reponse).StatusCode);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10, 10)]
    [InlineData(500, 50)]
    public async Task TopProduits_BorneLeNombreDemande(int demande, int attendu)
    {
        _serviceMock.Setup(s => s.ObtenirTopProduitsAsync(It.IsAny<int>(), null, null)).ReturnsAsync(new List<TopProduitDto>());

        await _controller.TopProduits(demande);

        _serviceMock.Verify(s => s.ObtenirTopProduitsAsync(attendu, null, null), Times.Once);
    }

    [Fact]
    public async Task TableauDeBord_RetourneOkAvecLeTableau()
    {
        var tableau = new TableauDeBordDto();
        _serviceMock.Setup(s => s.ObtenirTableauDeBordAsync(null, null)).ReturnsAsync(tableau);

        var ok = Assert.IsType<OkObjectResult>(await _controller.TableauDeBord(null, null));

        Assert.Same(tableau, ok.Value);
    }

    [Fact]
    public async Task ExporterChiffreAffaires_RetourneUnFichierCsv()
    {
        _serviceMock.Setup(s => s.ExporterChiffreAffairesCsvAsync(null, null)).ReturnsAsync("a;b");

        var fichier = Assert.IsType<FileContentResult>(await _controller.ExporterChiffreAffaires(null, null));

        Assert.Equal("text/csv", fichier.ContentType);
        Assert.Equal("chiffre-affaires.csv", fichier.FileDownloadName);
    }
}