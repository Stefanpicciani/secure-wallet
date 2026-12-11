using SecureWallet.Application.Abstractions;
using SecureWallet.Application.Common;
using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Common;

namespace SecureWallet.Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> ListAsync(string? search, CancellationToken ct);
    Task<Result<CategoryDto>> GetAsync(Guid id, CancellationToken ct);

    /// <summary>Cria a categoria, ou devolve a que já existe com o mesmo nome normalizado.</summary>
    Task<Result<Upserted<CategoryDto>>> GetOrCreateAsync(CreateCategoryRequest request, CancellationToken ct);
}

public sealed class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork, TimeProvider clock)
    : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> ListAsync(string? search, CancellationToken ct)
    {
        var term = TextNormalizer.NormalizeName(search);
        var result = await categories.ListAsync(term.Length == 0 ? null : term, ct);
        return result.Select(CategoryDto.From).ToList();
    }

    public async Task<Result<CategoryDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct);
        return category is null ? CategoryErrors.NotFound(id) : CategoryDto.From(category);
    }

    public async Task<Result<Upserted<CategoryDto>>> GetOrCreateAsync(CreateCategoryRequest request, CancellationToken ct)
    {
        var normalized = TextNormalizer.NormalizeName(request.Name);

        var existing = await categories.GetByNormalizedNameAsync(normalized, ct);
        if (existing is not null)
        {
            return new Upserted<CategoryDto>(CategoryDto.From(existing), Created: false);
        }

        Category category;
        try
        {
            category = Category.Create(request.Name, request.Description, request.Origin, clock.GetUtcNow());
        }
        catch (DomainException ex)
        {
            return Error.Validation("category.invalid", ex.Message);
        }

        categories.Add(category);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return new Upserted<CategoryDto>(CategoryDto.From(category), Created: true);
        }
        catch (UniqueConstraintViolationException)
        {
            // Outro pedido criou a mesma categoria entre a verificação e o insert.
            var winner = await categories.GetByNormalizedNameAsync(normalized, ct);
            if (winner is null)
            {
                throw;
            }
            return new Upserted<CategoryDto>(CategoryDto.From(winner), Created: false);
        }
    }
}

public static class CategoryErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("category.not_found", $"Não existe categoria com id {id}.");
}
