using Microsoft.EntityFrameworkCore;
using SecureWallet.Application.Abstractions;
using SecureWallet.Domain.Categories;
using SecureWallet.Infrastructure.Persistence;

namespace SecureWallet.Infrastructure.Repositories;

internal sealed class CategoryRepository(WalletDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> ListAsync(string? normalizedSearch, CancellationToken ct)
    {
        var query = db.Categories.AsNoTracking();

        if (normalizedSearch is not null)
        {
            query = query.Where(c => c.NormalizedName.Contains(normalizedSearch));
        }

        return await query.OrderBy(c => c.Name).ToListAsync(ct);
    }

    // Com tracking: a categoria é associada à despesa que vai ser criada.
    public Task<Category?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken ct) =>
        db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.NormalizedName == normalizedName, ct);

    public void Add(Category category) => db.Categories.Add(category);
}
