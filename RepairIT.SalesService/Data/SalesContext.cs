using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Modeles;

namespace RepairIT.SalesService.Data;

public class SalesContext : DbContext
{
    public DbSet<Vente> Ventes => Set<Vente>();

    public SalesContext(DbContextOptions<SalesContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var vente = modelBuilder.Entity<Vente>();

        vente.Property(v => v.PrixUnitaire).HasPrecision(10, 2);
        vente.Property(v => v.Montant).HasPrecision(10, 2);

        vente.HasIndex(v => v.DateVente);
    }
}
