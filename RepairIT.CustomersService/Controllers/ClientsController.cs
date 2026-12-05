using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.CustomersService.Services;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _service;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IClientService service, ILogger<ClientsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenirParId(int id)
    {
        var client = await _service.ObtenirParIdAsync(id);
        if (client == null)
        {
            _logger.LogWarning("Client introuvable : Id {Id}", id);
            return NotFound();
        }

        return Ok(client);
    }

    [HttpPost]
    public async Task<IActionResult> Ajouter(Client client)
    {
        var cree = await _service.AjouterAsync(client);
        return CreatedAtAction(nameof(ObtenirParId), new { id = cree.Id }, cree);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> MettreAJour(int id, Client client)
    {
        if (!await _service.MettreAJourAsync(id, client))
        {
            _logger.LogWarning("Modification impossible, client introuvable : Id {Id}", id);
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("export")]
    public async Task<IActionResult> Exporter()
    {
        var csv = await _service.ExporterCsvAsync();

        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", "clients.csv");
    }
}
