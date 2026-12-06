using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Modeles;

namespace RepairIT.CustomersService.Data;

public class CustomersContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();

    public CustomersContext(DbContextOptions<CustomersContext> options) : base(options)
    {
    }
}
