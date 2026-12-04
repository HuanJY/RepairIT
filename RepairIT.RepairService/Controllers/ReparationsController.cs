using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.RepairService.Controllers;

// API REST des réparations → /api/reparations
[ApiController]
[Route("api/[controller]")]
public class ReparationsController : ControllerBase
{
    private readonly IReparationService _service;
    private readonly ILogger<ReparationsController> _logger;

    // Le service et le logger sont fournis par l'injection de dépendances
    public ReparationsController(IReparationService service, ILogger<ReparationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // GET /api/reparations → 200 : liste des réparations
    [HttpGet]
    public async Task<IActionResult> Lister()
    {
        return Ok(await _service.ListerAsync());
    }

    // GET /api/reparations/{id} → 200 si trouvée, 404 sinon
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

    // POST /api/reparations → 201 : réparation enregistrée (400 si les données sont invalides)
    [HttpPost]
    public async Task<IActionResult> Enregistrer(ReparationCreationDto dto)
    {
        var creee = await _service.EnregistrerAsync(dto);
        return CreatedAtAction(nameof(ObtenirParId), new { id = creee.Id }, creee);
    }

    // PUT /api/reparations/{id}/statut → 204, 404 si introuvable, 409 si le changement n'est pas autorisé
    [HttpPut("{id:int}/statut")]
    public async Task<IActionResult> ChangerStatut(int id, ChangementStatutDto dto)
    {
        return Traduire(await _service.ChangerStatutAsync(id, dto.Statut),
            "Ce changement de statut n'est pas autorisé.");
    }

    // PUT /api/reparations/{id}/cloture → 204, 404 si introuvable, 409 si déjà terminée, livrée ou annulée
    [HttpPut("{id:int}/cloture")]
    public async Task<IActionResult> Cloturer(int id, ClotureReparationDto dto)
    {
        return Traduire(await _service.CloturerAsync(id, dto.Montant),
            "Cette réparation est déjà terminée, livrée ou annulée.");
    }

    // Convertit le résultat du service en réponse HTTP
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
