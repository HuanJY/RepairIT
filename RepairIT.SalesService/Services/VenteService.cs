using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Modeles;
using Microsoft.Extensions.Options;

namespace RepairIT.SalesService.Services;


public class VenteService : IVenteService
{
    private readonly SalesContext _context;
    private readonly ICatalogueClient _catalogue;
    private readonly ILogger<VenteService> _logger;
    private readonly TableauDeBordOptions _tableauDeBordOptions;

    public VenteService(SalesContext context, ICatalogueClient catalogue, ILogger<VenteService> logger, IOptions<TableauDeBordOptions> tableauDeBordOptions)
    {
        _context = context;
        _catalogue = catalogue;
        _logger = logger;
        _tableauDeBordOptions = tableauDeBordOptions.Value;
    }

    public async Task<List<Vente>> ListerAsync(DateTime? debut, DateTime? fin)
    {
        return await Filtrer(debut, fin)
            .OrderByDescending(v => v.DateVente)
            .ToListAsync();
    }

    public async Task<Vente?> ObtenirParIdAsync(int id)
    {
        return await _context.Ventes.FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<ResultatVente> EnregistrerAsync(VenteCreationDto dto)
    {
        try
        {
            
            var ordinateur = await _catalogue.ObtenirOrdinateurAsync(dto.OrdinateurId);
            if (ordinateur == null)
            {
                _logger.LogWarning("Vente refusée : ordinateur {Id} introuvable dans le catalogue", dto.OrdinateurId);
                return new ResultatVente(StatutEnregistrementVente.OrdinateurIntrouvable);
            }

            if (ordinateur.Stock < dto.Quantite)
            {
                _logger.LogWarning("Vente refusée : stock insuffisant pour l'ordinateur {Id} ({Stock} en stock, {Quantite} demandés)",
                    ordinateur.Id, ordinateur.Stock, dto.Quantite);
                return new ResultatVente(StatutEnregistrementVente.StockInsuffisant);
            }

             
            ordinateur.Stock -= dto.Quantite;
            if (!await _catalogue.MettreAJourOrdinateurAsync(ordinateur))
            {
                _logger.LogError("Vente refusée : le catalogue n'a pas accepté la mise à jour du stock de l'ordinateur {Id}", ordinateur.Id);
                return new ResultatVente(StatutEnregistrementVente.CatalogueIndisponible);
            }

             
            var vente = new Vente
            {
                DateVente = DateTime.UtcNow,
                OrdinateurId = ordinateur.Id,
                NomOrdinateur = $"{ordinateur.Marque} {ordinateur.Nom}",
                Quantite = dto.Quantite,
                PrixUnitaire = ordinateur.Prix,
                Montant = ordinateur.Prix * dto.Quantite,
                ClientId = dto.ClientId,
                UtilisateurId = dto.UtilisateurId
            };

            _context.Ventes.Add(vente);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Vente enregistrée : Id {Id}, {Quantite} × {Nom}, {Montant} €",
                vente.Id, vente.Quantite, vente.NomOrdinateur, vente.Montant);
            return new ResultatVente(StatutEnregistrementVente.Reussi, vente);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Vente refusée : le catalogue ne répond pas");
            return new ResultatVente(StatutEnregistrementVente.CatalogueIndisponible);
        }
    }

    public async Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync(DateTime? debut, DateTime? fin)
    {
        
        var parMois = await Filtrer(debut, fin)
            .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new ChiffreAffairesMoisDto
            {
                Annee = g.Key.Year,
                Mois = g.Key.Month,
                Total = g.Sum(v => v.Montant),
                NombreVentes = g.Count()
            })
            .ToListAsync();

        return new ChiffreAffairesDto
        {
            Debut = debut,
            Fin = fin,
            ParMois = parMois,
            Total = parMois.Sum(m => m.Total),
            NombreVentes = parMois.Sum(m => m.NombreVentes)
        };
    }

    public async Task<List<TopProduitDto>> ObtenirTopProduitsAsync(int nombre, DateTime? debut, DateTime? fin)
    {
        return await Filtrer(debut, fin)
            .GroupBy(v => v.OrdinateurId)
            .OrderByDescending(g => g.Sum(v => v.Quantite))
            .ThenByDescending(g => g.Sum(v => v.Montant))
            .Take(nombre)
            .Select(g => new TopProduitDto
            {
                OrdinateurId = g.Key,
                NomOrdinateur = g.Max(v => v.NomOrdinateur)!,
                QuantiteVendue = g.Sum(v => v.Quantite),
                Montant = g.Sum(v => v.Montant)
            })
            .ToListAsync();
    }

    public async Task<StatistiquesVentesDto> CalculerStatistiquesAsync(DateTime? debut, DateTime? fin)
    {
        var ventes = Filtrer(debut, fin);

        var nombreVentes = await ventes.CountAsync();
        if (nombreVentes == 0)
            return new StatistiquesVentesDto();

        var chiffreAffaires = await ventes.SumAsync(v => v.Montant);

        return new StatistiquesVentesDto
        {
            NombreVentes = nombreVentes,
            QuantiteVendue = await ventes.SumAsync(v => v.Quantite),
            ChiffreAffaires = chiffreAffaires,
            PanierMoyen = Math.Round(chiffreAffaires / nombreVentes, 2),
            NombreClients = await ventes.Select(v => v.ClientId).Distinct().CountAsync(),
            PremiereVente = await ventes.MinAsync(v => v.DateVente),
            DerniereVente = await ventes.MaxAsync(v => v.DateVente)
        };
    }

    public async Task<string> ExporterChiffreAffairesCsvAsync(DateTime? debut, DateTime? fin)
    {
        var chiffreAffaires = await CalculerChiffreAffairesAsync(debut, fin);

        var csv = new StringBuilder();
        csv.AppendLine("Annee;Mois;NombreVentes;ChiffreAffaires");
        foreach (var mois in chiffreAffaires.ParMois)
            csv.AppendLine($"{mois.Annee};{mois.Mois:00};{mois.NombreVentes};{Euros(mois.Total)}");
        csv.AppendLine($"Total;;{chiffreAffaires.NombreVentes};{Euros(chiffreAffaires.Total)}");

        _logger.LogInformation("Export CSV du chiffre d'affaires ({Mois} mois)", chiffreAffaires.ParMois.Count);
        return csv.ToString();
    }

    public async Task<string> ExporterTopProduitsCsvAsync(int nombre, DateTime? debut, DateTime? fin)
    {
        var top = await ObtenirTopProduitsAsync(nombre, debut, fin);

        var csv = new StringBuilder();
        csv.AppendLine("Rang;OrdinateurId;Ordinateur;QuantiteVendue;Montant");
        for (var i = 0; i < top.Count; i++)
            csv.AppendLine($"{i + 1};{top[i].OrdinateurId};{top[i].NomOrdinateur.Replace(";", ",")};{top[i].QuantiteVendue};{Euros(top[i].Montant)}");

        _logger.LogInformation("Export CSV du top {Nombre} des produits vendus", top.Count);
        return csv.ToString();
    }

        private IQueryable<Vente> Filtrer(DateTime? debut, DateTime? fin)
    {
        var requete = _context.Ventes.AsQueryable();

        if (debut.HasValue)
        {
            var depuis = DateTime.SpecifyKind(debut.Value.Date, DateTimeKind.Utc);
            requete = requete.Where(v => v.DateVente >= depuis);
        }

        if (fin.HasValue)
        {
            var avant = DateTime.SpecifyKind(fin.Value.Date.AddDays(1), DateTimeKind.Utc);
            requete = requete.Where(v => v.DateVente < avant);
        }

        return requete;
    }

    
    private static string Euros(decimal montant)
    {
        return montant.ToString("0.00", CultureInfo.GetCultureInfo("fr-FR"));
    }

    public async Task<TableauDeBordDto> ObtenirTableauDeBordAsync(DateTime? debut, DateTime? fin)
{
    // Requêtes enchaînées : un DbContext ne supporte pas les requêtes en parallèle (pas de Task.WhenAll)
    var statistiques = await CalculerStatistiquesAsync(debut, fin);
    var chiffreAffaires = await CalculerChiffreAffairesAsync(debut, fin);
    var topProduits = await ObtenirTopProduitsAsync(_tableauDeBordOptions.TailleTopProduits, debut, fin);
    var dernieresVentes = await Filtrer(debut, fin)
        .OrderByDescending(v => v.DateVente)
        .Take(_tableauDeBordOptions.NombreDernieresVentes)
        .ToListAsync();

    _logger.LogInformation("Tableau de bord calculé : {NombreVentes} vente(s), {ChiffreAffaires} €",
        statistiques.NombreVentes, statistiques.ChiffreAffaires);

    return new TableauDeBordDto
    {
        Debut = debut,
        Fin = fin,
        Statistiques = statistiques,
        ChiffreAffairesParMois = chiffreAffaires.ParMois,
        TopProduits = topProduits,
        DernieresVentes = dernieresVentes
    };
}
}
