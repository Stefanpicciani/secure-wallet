using Microsoft.EntityFrameworkCore;
using SecureWallet.Api.Domain;

namespace SecureWallet.Api.Infrastructure;

public class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).HasMaxLength(80).IsRequired();
            entity.Property(c => c.NormalizedName).HasMaxLength(80).IsRequired();
            entity.HasIndex(c => c.NormalizedName).IsUnique();
            entity.Property(c => c.Description).HasMaxLength(300);
            entity.Property(c => c.Origin).HasConversion<string>().HasMaxLength(20);

            entity.HasData(CategorySeed.All);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("Expenses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Merchant).HasMaxLength(120);
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.Currency).HasMaxLength(3).IsFixedLength().IsRequired();
            entity.Property(e => e.Frequency).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Source).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.SourceMessageId).HasMaxLength(200);
            entity.Property(e => e.AttachmentUrl).HasMaxLength(2048);

            // Idempotência: a mesma mensagem nunca gera duas despesas.
            entity.HasIndex(e => e.SourceMessageId)
                .IsUnique()
                .HasFilter("\"SourceMessageId\" IS NOT NULL");

            // Consulta principal do dashboard: despesas de um ciclo.
            entity.HasIndex(e => new { e.CycleYear, e.CycleMonth });

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Expenses)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
