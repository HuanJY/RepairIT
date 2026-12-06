using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.CustomersService.Controllers;
using RepairIT.CustomersService.Services;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Tests;

// Tests unitaires du contrôleur : le service est remplacé par un mock (Moq)
public class ClientsControllerTests
{
    private readonly Mock<IClientService> _serviceMock = new();
    private readonly ClientsController _controller;

    public ClientsControllerTests()
    {
        _controller = new ClientsController(_serviceMock.Object, NullLogger<ClientsController>.Instance);
    }

    [Fact]
    public async Task ObtenirParId_ClientInexistant_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.ObtenirParIdAsync(42)).ReturnsAsync((Client?)null);

        Assert.IsType<NotFoundResult>(await _controller.ObtenirParId(42));
    }

    [Fact]
    public async Task Ajouter_RetourneCreatedAvecLId()
    {
        _serviceMock.Setup(s => s.AjouterAsync(It.IsAny<Client>())).ReturnsAsync(new Client { Id = 7 });

        var created = Assert.IsType<CreatedAtActionResult>(await _controller.Ajouter(new Client()));

        Assert.Equal(7, created.RouteValues!["id"]);
    }

    [Fact]
    public async Task MettreAJour_ClientInexistant_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.MettreAJourAsync(42, It.IsAny<Client>())).ReturnsAsync(false);

        Assert.IsType<NotFoundResult>(await _controller.MettreAJour(42, new Client()));
    }

    [Fact]
    public async Task Exporter_RetourneUnFichierCsv()
    {
        _serviceMock.Setup(s => s.ExporterCsvAsync()).ReturnsAsync("Id;Nom\n");

        var fichier = Assert.IsType<FileContentResult>(await _controller.Exporter());

        Assert.Equal("text/csv", fichier.ContentType);
        Assert.Equal("clients.csv", fichier.FileDownloadName);
    }
}
