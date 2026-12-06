using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Data;

public static class CustomersDbInitializer
{
    // Applique les migrations puis ajoute quelques clients si la table est vide
    public static void Initialiser(CustomersContext context, ILogger logger, bool chargerJeuDeDonnees = true)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des clients prête");
        if (!chargerJeuDeDonnees || context.Clients.Any())
            return;

        context.Clients.AddRange(CreerJeuDeDonnees());
        context.SaveChanges();
        logger.LogInformation("Clients initialisés avec le jeu de données de départ");
    }

    private static List<Client> CreerJeuDeDonnees()
    {
        var maintenant = DateTime.UtcNow;
        return new List<Client>
        {
            new() { Nom = "Martin", Prenom = "Alice", Telephone = "0612345678", Email = "alice.martin@mail.fr", AdressePostale = "12 rue de la Paix, 75002 Paris", DateCreation = maintenant },
            new() { Nom = "Bernard", Prenom = "Lucas", Telephone = "0698765432", Email = "lucas.bernard@mail.fr", AdressePostale = "5 avenue Jean Jaurès, 69007 Lyon", DateCreation = maintenant },
            new() { Nom = "Dubois", Prenom = "Emma", Telephone = "0745128963", Email = null, AdressePostale = "8 place du Capitole, 31000 Toulouse", DateCreation = maintenant },
            new() { Nom = "Petit", Prenom = "Hugo", Telephone = "0133445566", Email = "hugo.petit@mail.fr", AdressePostale = "27 boulevard Victor Hugo, 94200 Ivry-sur-Seine", DateCreation = maintenant }
        };
    }
}
