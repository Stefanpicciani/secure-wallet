using Microsoft.EntityFrameworkCore;
using SecureWallet.Api.Common;
using SecureWallet.Api.Contracts;
using SecureWallet.Api.Domain;
using SecureWallet.Api.Infrastructure;

namespace SecureWallet.Api.Services;

public class CategoryService(WalletDbContext db, TimeProvider clock)
{
    public async Task<IReadOnlyList<CategoryResponse>> ListAsync(string? search, CancellationToken ct)
    {
        var query = db.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = TextNormalizer.NormalizeName(search);
            query = query.Where(c => c.NormalizedName.Contains(term));
        }

        var categories = await query.OrderBy(c => c.Name).ToListAsync(ct);
        return categories.Select(CategoryResponse.From).ToList();
    }

    public async Task<CategoryResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var category = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        return category is null ? null : CategoryResponse.From(category);
    }

    /// <summary>
    /// Cria a categoria, ou devolve a que já existe com o mesmo nome normalizado.
    /// Created = false quando já existia, assim o agente pode chamar sem medo de duplicar.
    /// </summary>
    public async Task<(CategoryResponse Category, bool Created)> GetOrCreateAsync(CreateCategoryRequest request, CancellationToken ct)
    {
        var normalized = TextNormalizer.NormalizeName(request.Name);

        var existing = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.NormalizedName == normalized, ct);
        if (existing is not null)
        {
            return (CategoryResponse.From(existing), false);
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            NormalizedName = normalized,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Origin = request.Origin == CategoryOrigin.Seed ? CategoryOrigin.User : request.Origin,
            CreatedAt = clock.GetUtcNow()
        };

        db.Categories.Add(category);

        try
        {
            await db.SaveChangesAsync(ct);
            return (CategoryResponse.From(category), true);
        }
        catch (DbUpdateException)
        {
            // Outro pedido criou a mesma categoria entre a verificação e o insert.
            db.Entry(category).State = EntityState.Detached;
            var winner = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.NormalizedName == normalized, ct);
            if (winner is null)
            {
                throw;
            }
            return (CategoryResponse.From(winner), false);
        }
    }
}
