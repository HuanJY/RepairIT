using Microsoft.EntityFrameworkCore;

namespace RepairIT.CustomersService.Data;

public static class CustomersDbInitializer
{
    public static void Initialiser(CustomersContext context, ILogger logger)
    {
        if (context.Database.IsRelational())
            context.Database.Migrate();
        else
            context.Database.EnsureCreated();

        logger.LogInformation("Base de données des clients prête");
    }
}
