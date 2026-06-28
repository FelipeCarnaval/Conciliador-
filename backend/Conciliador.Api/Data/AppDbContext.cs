using Conciliador.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Conciliador.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Conciliacao> Conciliacoes => Set<Conciliacao>();
    public DbSet<ItemConciliacao> ItensConciliacao => Set<ItemConciliacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Conciliacao>(e =>
        {
            e.Property(c => c.ValorConciliado).HasPrecision(14, 2);
            e.HasIndex(c => c.CriadoEm);
        });

        modelBuilder.Entity<ItemConciliacao>(e =>
        {
            e.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.ValorA).HasPrecision(14, 2);
            e.Property(i => i.ValorB).HasPrecision(14, 2);
            e.Property(i => i.Delta).HasPrecision(14, 2);

            e.HasOne(i => i.Conciliacao)
                .WithMany(c => c.Itens)
                .HasForeignKey(i => i.ConciliacaoId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
