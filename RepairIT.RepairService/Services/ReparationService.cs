using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.RepairService.Services;

public class ReparationService : IReparationService
{
    private readonly RepairContext _context;
    private readonly ILogger<ReparationService> _logger;

    public ReparationService(RepairContext context, ILogger<ReparationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Reparation>> ListerAsync()
    {
        _logger.LogDebug("Liste des réparations demandée");
        return await _context.Reparations
            .OrderByDescending(r => r.DateDepot)
            .ToListAsync();
    }

    public async Task<Reparation?> ObtenirParIdAsync(int id)
    {
        _logger.LogDebug("Recherche de la réparation {Id}", id);
        return await _context.Reparations.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Reparation> EnregistrerAsync(ReparationCreationDto dto)
    {
        var reparation = new Reparation
        {
            ClientId = dto.ClientId,
            OrdinateurId = dto.OrdinateurId,
            UtilisateurId = dto.UtilisateurId,
            Type = dto.Type,
            Description = dto.Description?.Trim(),
            DateDepot = DateTime.UtcNow,
            Statut = StatutReparation.EnAttente,
            Montant = 0
        };

        _context.Reparations.Add(reparation);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Réparation enregistrée : Id {Id}, client {ClientId}, ordinateur {OrdinateurId}",
            reparation.Id, reparation.ClientId, reparation.OrdinateurId);
        return reparation;
    }

    public async Task<ResultatOperation> ChangerStatutAsync(int id, StatutReparation nouveauStatut)
    {
        var reparation = await ObtenirParIdAsync(id);
        if (reparation == null)
            return ResultatOperation.Introuvable;

        if (!TransitionAutorisee(reparation.Statut, nouveauStatut))
        {
            _logger.LogWarning("Changement de statut refusé : réparation {Id}, {Actuel} → {Nouveau}",
                id, reparation.Statut, nouveauStatut);
            return ResultatOperation.Refuse;
        }

        reparation.Statut = nouveauStatut;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Réparation {Id} : statut {Statut}", id, nouveauStatut);
        return ResultatOperation.Reussi;
    }

    public async Task<ResultatOperation> CloturerAsync(int id, decimal montant)
    {
        var reparation = await ObtenirParIdAsync(id);
        if (reparation == null)
            return ResultatOperation.Introuvable;

        if (EstTerminee(reparation.Statut))
        {
            _logger.LogWarning("Clôture refusée : réparation {Id} déjà au statut {Statut}", id, reparation.Statut);
            return ResultatOperation.Refuse;
        }

        reparation.Statut = StatutReparation.Termine;
        reparation.DateCloture = DateTime.UtcNow;
        reparation.Montant = montant;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Réparation {Id} clôturée, montant {Montant} €", id, montant);
        return ResultatOperation.Reussi;
    }

    private static bool EstTerminee(StatutReparation statut)
    {
        return statut is StatutReparation.Termine or StatutReparation.Livre or StatutReparation.Annule;
    }

    private static bool TransitionAutorisee(StatutReparation actuel, StatutReparation nouveau)
    {
        if (nouveau == StatutReparation.Termine)
            return false;

        if (actuel == StatutReparation.Termine)
            return nouveau == StatutReparation.Livre;

        if (actuel is StatutReparation.Livre or StatutReparation.Annule)
            return false;

        return nouveau != StatutReparation.Livre;
    }
}
