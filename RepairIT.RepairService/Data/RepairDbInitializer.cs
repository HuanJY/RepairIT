using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Modeles;

namespace RepairIT.RepairService.Data;

public static class RepairDbInitializer
{
    // Applique les migrations puis ajoute quelques réparations si la table est vide
    public static void Initialiser(RepairContext context, ILogger logger, bool chargerJeuDeDonnees = true)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des réparations prête");
        if (!chargerJeuDeDonnees || context.Reparations.Any())
            return;

        context.Reparations.AddRange(CreerJeuDeDonnees());
        context.SaveChanges();
        logger.LogInformation("Réparations initialisées avec le jeu de données de départ");
    }

    // Les Id font référence aux jeux de données des autres services (clients 1-4, ordinateurs 1-6, utilisateurs 2-3)
    private static List<Reparation> CreerJeuDeDonnees()
    {
        var maintenant = DateTime.UtcNow;
        return new List<Reparation>
        {
            new() { ClientId = 1, OrdinateurId = 1, UtilisateurId = 2, Type = TypeReparation.ChangementEcran, Description = "Écran fissuré après une chute", Statut = StatutReparation.EnAttente, DateDepot = maintenant.AddDays(-1) },
            new() { ClientId = 2, OrdinateurId = 2, UtilisateurId = 3, Type = TypeReparation.Diagnostic, Description = "Le PC ne démarre plus", Statut = StatutReparation.Diagnostic, DateDepot = maintenant.AddDays(-3) },
            new() { ClientId = 3, OrdinateurId = 3, UtilisateurId = 2, Type = TypeReparation.ChangementBatterie, Description = "Autonomie inférieure à 1 heure", Statut = StatutReparation.EnCours, DateDepot = maintenant.AddDays(-5) },
            new() { ClientId = 1, OrdinateurId = 4, UtilisateurId = 3, Type = TypeReparation.SuppressionVirus, Description = "Publicités intempestives au démarrage", Statut = StatutReparation.Termine, Montant = 59.90m, DateDepot = maintenant.AddDays(-10), DateCloture = maintenant.AddDays(-8) },
            new() { ClientId = 4, OrdinateurId = 5, UtilisateurId = 2, Type = TypeReparation.ChangementSsd, Description = "Remplacement par un SSD de 1 To", Statut = StatutReparation.Livre, Montant = 149.00m, DateDepot = maintenant.AddDays(-20), DateCloture = maintenant.AddDays(-17) },
            new() { ClientId = 2, OrdinateurId = 6, UtilisateurId = 3, Type = TypeReparation.RecuperationDonnees, Description = "Client finalement non intéressé par le devis", Statut = StatutReparation.Annule, DateDepot = maintenant.AddDays(-15) }
        };
    }
}
