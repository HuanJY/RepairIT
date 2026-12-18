using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentesController : ControllerBase
{
    private const int TopParDefaut = 5;
    private const int TopMaximum = 50;

    private readonly IVenteService _service;
    private readonly ILogger<VentesController> _logger;

    public VentesController(IVenteService service, ILogger<VentesController> logger)
    {
        _service = service;
        _logger = logger;
    }


    [HttpGet]
    public async Task<IActionResult> Lister(DateTime? debut, DateTime? fin)
    {
        return Ok(await _service.ListerAsync(debut, fin));
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenirParId(int id)
    {
        var vente = await _service.ObtenirParIdAsync(id);
        if (vente == null)
        {
            _logger.LogWarning("Vente introuvable : Id {Id}", id);
            return NotFound();
        }

        return Ok(vente);
    }


    [HttpPost]
    public async Task<IActionResult> Enregistrer(VenteCreationDto dto)
    {
        var resultat = await _service.EnregistrerAsync(dto);

        return resultat.Statut switch
        {
            StatutEnregistrementVente.Reussi =>
                CreatedAtAction(nameof(ObtenirParId), new { id = resultat.Vente!.Id }, resultat.Vente),
            StatutEnregistrementVente.OrdinateurIntrouvable =>
                BadRequest("Cet ordinateur n'existe pas dans le catalogue."),
            StatutEnregistrementVente.StockInsuffisant =>
                Conflict("Stock insuffisant pour cette vente."),
            _ =>
                StatusCode(StatusCodes.Status503ServiceUnavailable, "Le catalogue est indisponible, réessayez plus tard.")
        };
    }

    [HttpGet("chiffre-affaires")]
    public async Task<IActionResult> ChiffreAffaires(DateTime? debut, DateTime? fin)
    {
        return Ok(await _service.CalculerChiffreAffairesAsync(debut, fin));
    }

    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExporterChiffreAffaires(DateTime? debut, DateTime? fin)
    {
        return FichierCsv(await _service.ExporterChiffreAffairesCsvAsync(debut, fin), "chiffre-affaires.csv");
    }

    
    [HttpGet("top-produits")]
    public async Task<IActionResult> TopProduits(int nombre = TopParDefaut, DateTime? debut = null, DateTime? fin = null)
    {
        return Ok(await _service.ObtenirTopProduitsAsync(Borner(nombre), debut, fin));
    }

    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExporterTopProduits(int nombre = TopParDefaut, DateTime? debut = null, DateTime? fin = null)
    {
        return FichierCsv(await _service.ExporterTopProduitsCsvAsync(Borner(nombre), debut, fin), "top-produits.csv");
    }

    [HttpGet("statistiques")]
    public async Task<IActionResult> Statistiques(DateTime? debut, DateTime? fin)
    {
        return Ok(await _service.CalculerStatistiquesAsync(debut, fin));
    }


    private static int Borner(int nombre)
    {
        return Math.Clamp(nombre, 1, TopMaximum);
    }

    private FileContentResult FichierCsv(string csv, string nomFichier)
    {
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", nomFichier);
    }

    [HttpGet("tableau-de-bord")]
    public async Task<IActionResult> TableauDeBord(DateTime? debut, DateTime? fin)
    {
        return Ok(await _service.ObtenirTableauDeBordAsync(debut, fin));
    }
}
