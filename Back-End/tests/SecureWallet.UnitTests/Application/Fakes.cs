using SecureWallet.Application.Abstractions;
using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.UnitTests.Application;

internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

internal sealed class InMemoryStore : ICategoryRepository, IExpenseRepository, IUnitOfWork
{
    public List<Category> Categories { get; } = [];
    public List<Expense> Expenses { get; } = [];
    public int SaveCount { get; private set; }

    private readonly List<Category> _pendingCategories = [];
    private readonly List<Expense> _pendingExpenses = [];

    Task<IReadOnlyList<Category>> ICategoryRepository.ListAsync(string? normalizedSearch, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Category>>(Categories
            .Where(c => normalizedSearch is null || c.NormalizedName.Contains(normalizedSearch))
            .ToList());

    Task<Category?> ICategoryRepository.GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Categories.FirstOrDefault(c => c.Id == id));

    public Task<Category?> GetByNormalizedNameAsync(string normalizedName, CancellationToken ct) =>
        Task.FromResult(Categories.FirstOrDefault(c => c.NormalizedName == normalizedName));

    public void Add(Category category) => _pendingCategories.Add(category);

    Task<Expense?> IExpenseRepository.GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Expenses.FirstOrDefault(e => e.Id == id));

    public Task<Expense?> GetBySourceMessageIdAsync(string sourceMessageId, CancellationToken ct) =>
        Task.FromResult(Expenses.FirstOrDefault(e => e.SourceMessageId == sourceMessageId));

    public Task<IReadOnlyList<Expense>> ListByCycleAsync(int cycleYear, int cycleMonth, Guid? categoryId, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Expense>>(Expenses
            .Where(e => e.CycleYear == cycleYear && e.CycleMonth == cycleMonth)
            .Where(e => categoryId is null || e.CategoryId == categoryId)
            .ToList());

    public Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(int cycleYear, int cycleMonth, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<CategoryTotal>>(Expenses
            .Where(e => e.CycleYear == cycleYear && e.CycleMonth == cycleMonth)
            .GroupBy(e => new { e.CategoryId, e.Category.Name, e.Currency })
            .Select(g => new CategoryTotal(g.Key.CategoryId, g.Key.Name, g.Key.Currency, g.Sum(e => e.Amount), g.Count()))
            .ToList());

    public void Add(Expense expense) => _pendingExpenses.Add(expense);

    public Task SaveChangesAsync(CancellationToken ct)
    {
        Categories.AddRange(_pendingCategories);
        Expenses.AddRange(_pendingExpenses);
        _pendingCategories.Clear();
        _pendingExpenses.Clear();
        SaveCount++;
        return Task.CompletedTask;
    }
}
