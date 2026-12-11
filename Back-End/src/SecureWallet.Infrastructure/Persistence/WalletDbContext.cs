using Microsoft.EntityFrameworkCore;
using Npgsql;
using SecureWallet.Application.Abstractions;
using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.Infrastructure.Persistence;

public class WalletDbContext(DbContextOptions<WalletDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Expense> Expenses => Set<Expense>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WalletDbContext).Assembly);
    }

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } pg)
        {
            // Descarta as entidades pendentes para o contexto poder voltar a ser usado no mesmo pedido.
            ChangeTracker.Clear();
            throw new UniqueConstraintViolationException(pg.ConstraintName, ex);
        }
    }
}
