using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.RepairService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReparationsController : ControllerBase
{
    private readonly IReparationService _service;
    private readonly ILogger<ReparationsController> _logger;

    public ReparationsController(IReparationService service, ILogger<ReparationsController> logger)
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
        var reparation = await _service.ObtenirParIdAsync(id);
        if (reparation == null)
        {
            _logger.LogWarning("Réparation introuvable : Id {Id}", id);
            return NotFound();
        }

        return Ok(reparation);
    }

    [HttpPost]
    public async Task<IActionResult> Enregistrer(ReparationCreationDto dto)
    {
        var creee = await _service.EnregistrerAsync(dto);
        return CreatedAtAction(nameof(ObtenirParId), new { id = creee.Id }, creee);
    }

    [HttpPut("{id:int}/statut")]
    public async Task<IActionResult> ChangerStatut(int id, ChangementStatutDto dto)
    {
        return Traduire(await _service.ChangerStatutAsync(id, dto.Statut),
            "Ce changement de statut n'est pas autorisé.");
    }

    [HttpPut("{id:int}/cloture")]
    public async Task<IActionResult> Cloturer(int id, ClotureReparationDto dto)
    {
        return Traduire(await _service.CloturerAsync(id, dto.Montant),
            "Cette réparation est déjà terminée, livrée ou annulée.");
    }

    private IActionResult Traduire(ResultatOperation resultat, string messageRefus)
    {
        return resultat switch
        {
            ResultatOperation.Reussi => NoContent(),
            ResultatOperation.Introuvable => NotFound(),
            _ => Conflict(messageRefus)
        };
    }
}
