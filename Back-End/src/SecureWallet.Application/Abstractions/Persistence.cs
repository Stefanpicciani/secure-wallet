using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> ListAsync(string? normalizedSearch, CancellationToken ct);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken ct);
    void Add(Category category);
}

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Expense?> GetBySourceMessageIdAsync(string sourceMessageId, CancellationToken ct);
    Task<IReadOnlyList<Expense>> ListByCycleAsync(int cycleYear, int cycleMonth, Guid? categoryId, CancellationToken ct);
    Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(int cycleYear, int cycleMonth, CancellationToken ct);
    void Add(Expense expense);
}

/// <summary>Agregado calculado na base de dados para o resumo do ciclo.</summary>
public sealed record CategoryTotal(Guid CategoryId, string CategoryName, string Currency, decimal Total, int Count);

public interface IUnitOfWork
{
    /// <summary>
    /// Grava as alterações. Lança <see cref="UniqueConstraintViolationException"/> quando um índice
    /// único é violado (ex: duas execuções do agente para a mesma mensagem ao mesmo tempo).
    /// </summary>
    Task SaveChangesAsync(CancellationToken ct);
}

public sealed class UniqueConstraintViolationException(string? constraintName, Exception inner)
    : Exception($"Violação de índice único: {constraintName}", inner)
{
    public string? ConstraintName { get; } = constraintName;
}
