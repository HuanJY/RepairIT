using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Data;

public static class SalesDbInitializer
{
    public static void Initialiser(SalesContext context, ILogger logger, bool chargerJeuDeDonnees = true)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des ventes prête");
        if (!chargerJeuDeDonnees || context.Ventes.Any())
            return;

        context.Ventes.AddRange(CreerJeuDeDonnees());
        context.SaveChanges();
        logger.LogInformation("Ventes initialisées avec le jeu de données de départ");
    }

    private static List<Vente> CreerJeuDeDonnees()
    {
        var maintenant = DateTime.UtcNow;
        return new List<Vente>
        {
            CreerVente(maintenant.AddDays(-80), 4, "Dell OptiPlex 7010", 849m, 2, clientId: 1, utilisateurId: 2),
            CreerVente(maintenant.AddDays(-62), 1, "Dell XPS 13", 1299m, 1, clientId: 2, utilisateurId: 3),
            CreerVente(maintenant.AddDays(-45), 2, "Lenovo ThinkPad T14", 1490m, 1, clientId: 3, utilisateurId: 2),
            CreerVente(maintenant.AddDays(-33), 4, "Dell OptiPlex 7010", 849m, 3, clientId: 4, utilisateurId: 3),
            CreerVente(maintenant.AddDays(-21), 3, "Apple MacBook Air M3", 1399m, 1, clientId: 1, utilisateurId: 2),
            CreerVente(maintenant.AddDays(-12), 1, "Dell XPS 13", 1299m, 2, clientId: 2, utilisateurId: 3),
            CreerVente(maintenant.AddDays(-6), 5, "Apple iMac 24", 1599m, 1, clientId: 3, utilisateurId: 2),
            CreerVente(maintenant.AddDays(-2), 2, "Lenovo ThinkPad T14", 1490m, 2, clientId: 4, utilisateurId: 3)
        };
    }

    private static Vente CreerVente(DateTime date, int ordinateurId, string nomOrdinateur, decimal prixUnitaire,
        int quantite, int clientId, int utilisateurId)
    {
        return new Vente
        {
            DateVente = date,
            OrdinateurId = ordinateurId,
            NomOrdinateur = nomOrdinateur,
            Quantite = quantite,
            PrixUnitaire = prixUnitaire,
            Montant = prixUnitaire * quantite,
            ClientId = clientId,
            UtilisateurId = utilisateurId
        };
    }
}