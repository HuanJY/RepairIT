using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Modeles;

namespace RepairIT.RepairService.Data;

public class RepairContext : DbContext
{
    public DbSet<Reparation> Reparations => Set<Reparation>();

    public RepairContext(DbContextOptions<RepairContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reparation>()
            .Property(r => r.Montant)
            .HasConversion<double>();
    }
}
