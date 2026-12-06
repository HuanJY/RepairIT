using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.RepairService.Tests;

// Tests unitaires du contrôleur : le service est remplacé par un mock (Moq)
public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> _serviceMock = new();
    private readonly ReparationsController _controller;

    public ReparationsControllerTests()
    {
        _controller = new ReparationsController(_serviceMock.Object, NullLogger<ReparationsController>.Instance);
    }

    [Fact]
    public async Task ObtenirParId_ReparationInexistante_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.ObtenirParIdAsync(42)).ReturnsAsync((Reparation?)null);

        Assert.IsType<NotFoundResult>(await _controller.ObtenirParId(42));
    }

    [Fact]
    public async Task Enregistrer_RetourneCreatedAvecLId()
    {
        _serviceMock.Setup(s => s.EnregistrerAsync(It.IsAny<ReparationCreationDto>())).ReturnsAsync(new Reparation { Id = 5 });

        var created = Assert.IsType<CreatedAtActionResult>(await _controller.Enregistrer(new ReparationCreationDto()));

        Assert.Equal(5, created.RouteValues!["id"]);
    }

    [Theory]
    [InlineData(ResultatOperation.Reussi, typeof(NoContentResult))]
    [InlineData(ResultatOperation.Introuvable, typeof(NotFoundResult))]
    [InlineData(ResultatOperation.Refuse, typeof(ConflictObjectResult))]
    public async Task Cloturer_TraduitLeResultatEnCodeHttp(ResultatOperation resultat, Type typeAttendu)
    {
        _serviceMock.Setup(s => s.CloturerAsync(1, 50m)).ReturnsAsync(resultat);

        var reponse = await _controller.Cloturer(1, new ClotureReparationDto { Montant = 50m });

        Assert.IsType(typeAttendu, reponse);
    }

    [Fact]
    public async Task ChangerStatut_Refuse_RetourneConflict()
    {
        _serviceMock.Setup(s => s.ChangerStatutAsync(1, StatutReparation.Livre)).ReturnsAsync(ResultatOperation.Refuse);

        var reponse = await _controller.ChangerStatut(1, new ChangementStatutDto { Statut = StatutReparation.Livre });

        Assert.IsType<ConflictObjectResult>(reponse);
    }
}
