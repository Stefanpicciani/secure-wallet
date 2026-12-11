using Microsoft.EntityFrameworkCore;
using SecureWallet.Application.Abstractions;
using SecureWallet.Domain.Expenses;
using SecureWallet.Infrastructure.Persistence;

namespace SecureWallet.Infrastructure.Repositories;

internal sealed class ExpenseRepository(WalletDbContext db) : IExpenseRepository
{
    public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct) =>
        db.Expenses.AsNoTracking().Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<Expense?> GetBySourceMessageIdAsync(string sourceMessageId, CancellationToken ct) =>
        db.Expenses.AsNoTracking().Include(e => e.Category).FirstOrDefaultAsync(e => e.SourceMessageId == sourceMessageId, ct);

    public async Task<IReadOnlyList<Expense>> ListByCycleAsync(int cycleYear, int cycleMonth, Guid? categoryId, CancellationToken ct)
    {
        var query = db.Expenses.AsNoTracking()
            .Include(e => e.Category)
            .Where(e => e.CycleYear == cycleYear && e.CycleMonth == cycleMonth);

        if (categoryId is not null)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        return await query
            .OrderByDescending(e => e.SpentAt)
            .ThenByDescending(e => e.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<CategoryTotal>> GetTotalsByCategoryAsync(int cycleYear, int cycleMonth, CancellationToken ct) =>
        await db.Expenses.AsNoTracking()
            .Where(e => e.CycleYear == cycleYear && e.CycleMonth == cycleMonth)
            .GroupBy(e => new { e.CategoryId, e.Category.Name, e.Currency })
            .Select(g => new CategoryTotal(g.Key.CategoryId, g.Key.Name, g.Key.Currency, g.Sum(e => e.Amount), g.Count()))
            .ToListAsync(ct);

    public void Add(Expense expense) => db.Expenses.Add(expense);
}
