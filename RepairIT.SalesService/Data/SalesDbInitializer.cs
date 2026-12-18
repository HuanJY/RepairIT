using Microsoft.EntityFrameworkCore;

namespace RepairIT.SalesService.Data;

public static class SalesDbInitializer
{
    public static void Initialiser(SalesContext context, ILogger logger)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des ventes prête");
    }
}
