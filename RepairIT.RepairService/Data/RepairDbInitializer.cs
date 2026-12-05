using Microsoft.EntityFrameworkCore;

namespace RepairIT.RepairService.Data;

public static class RepairDbInitializer
{
    public static void Initialiser(RepairContext context, ILogger logger)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des réparations prête");
    }
}
