using Microsoft.EntityFrameworkCore;
using SecureWallet.Api.Contracts;
using SecureWallet.Api.Cycles;
using SecureWallet.Api.Domain;
using SecureWallet.Api.Infrastructure;

namespace SecureWallet.Api.Services;

public enum CreateExpenseStatus
{
    Created,
    AlreadyExists,
    CategoryNotFound
}

public record CreateExpenseResult(CreateExpenseStatus Status, ExpenseResponse? Expense);

public class ExpenseService(WalletDbContext db, ICycleCalculator cycles, TimeProvider clock)
{
    public async Task<CreateExpenseResult> CreateAsync(CreateExpenseRequest request, CancellationToken ct)
    {
        var sourceMessageId = string.IsNullOrWhiteSpace(request.SourceMessageId) ? null : request.SourceMessageId.Trim();

        if (sourceMessageId is not null)
        {
            var duplicate = await FindBySourceMessageIdAsync(sourceMessageId, ct);
            if (duplicate is not null)
            {
                return new CreateExpenseResult(CreateExpenseStatus.AlreadyExists, duplicate);
            }
        }

        var category = await db.Categories.FirstOrDefaultAsync(c => c.Id == request.CategoryId, ct);
        if (category is null)
        {
            return new CreateExpenseResult(CreateExpenseStatus.CategoryNotFound, null);
        }

        var spentAt = request.SpentAt ?? cycles.Today();
        var cycle = cycles.ForDate(spentAt);

        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            Description = request.Description.Trim(),
            Merchant = string.IsNullOrWhiteSpace(request.Merchant) ? null : request.Merchant.Trim(),
            Amount = decimal.Round(request.Amount, 2, MidpointRounding.AwayFromZero),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "EUR" : request.Currency.Trim().ToUpperInvariant(),
            SpentAt = spentAt,
            CycleYear = cycle.Year,
            CycleMonth = cycle.Month,
            CategoryId = category.Id,
            Category = category,
            Frequency = request.Frequency,
            Source = request.Source,
            SourceMessageId = sourceMessageId,
            AttachmentUrl = string.IsNullOrWhiteSpace(request.AttachmentUrl) ? null : request.AttachmentUrl.Trim(),
            CreatedAt = clock.GetUtcNow()
        };

        db.Expenses.Add(expense);

        try
        {
            await db.SaveChangesAsync(ct);
            return new CreateExpenseResult(CreateExpenseStatus.Created, ExpenseResponse.From(expense));
        }
        catch (DbUpdateException) when (sourceMessageId is not null)
        {
            // Duas execuções do agente para a mesma mensagem ao mesmo tempo: fica a primeira.
            db.Entry(expense).State = EntityState.Detached;
            var winner = await FindBySourceMessageIdAsync(sourceMessageId, ct);
            if (winner is null)
            {
                throw;
            }
            return new CreateExpenseResult(CreateExpenseStatus.AlreadyExists, winner);
        }
    }

    public async Task<ExpenseResponse?> GetAsync(Guid id, CancellationToken ct)
    {
        var expense = await db.Expenses.AsNoTracking().Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id, ct);
        return expense is null ? null : ExpenseResponse.From(expense);
    }

    public async Task<IReadOnlyList<ExpenseResponse>> ListByCycleAsync(BudgetCycle cycle, Guid? categoryId, CancellationToken ct)
    {
        var query = db.Expenses.AsNoTracking()
            .Include(e => e.Category)
            .Where(e => e.CycleYear == cycle.Year && e.CycleMonth == cycle.Month);

        if (categoryId is not null)
        {
            query = query.Where(e => e.CategoryId == categoryId);
        }

        var expenses = await query.OrderByDescending(e => e.SpentAt).ToListAsync(ct);
        return expenses.Select(ExpenseResponse.From).ToList();
    }

    public async Task<CycleSummaryResponse> SummarizeAsync(BudgetCycle cycle, CancellationToken ct)
    {
        // Agregação em memória: o volume de um mês é pequeno e o SQLite não soma decimal no servidor.
        var rows = await db.Expenses.AsNoTracking()
            .Where(e => e.CycleYear == cycle.Year && e.CycleMonth == cycle.Month)
            .Select(e => new { e.CategoryId, CategoryName = e.Category!.Name, e.Currency, e.Amount })
            .ToListAsync(ct);

        var byCategory = rows
            .GroupBy(r => new { r.CategoryId, r.CategoryName, r.Currency })
            .Select(g => new CategoryTotalResponse(g.Key.CategoryId, g.Key.CategoryName, g.Key.Currency, g.Sum(r => r.Amount), g.Count()))
            .OrderByDescending(c => c.Total)
            .ToList();

        var totals = rows
            .GroupBy(r => r.Currency)
            .Select(g => new CurrencyTotalResponse(g.Key, g.Sum(r => r.Amount)))
            .OrderByDescending(t => t.Total)
            .ToList();

        return new CycleSummaryResponse(CycleResponse.From(cycle, cycles.Current()), rows.Count, totals, byCategory);
    }

    private async Task<ExpenseResponse?> FindBySourceMessageIdAsync(string sourceMessageId, CancellationToken ct)
    {
        var expense = await db.Expenses.AsNoTracking()
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.SourceMessageId == sourceMessageId, ct);
        return expense is null ? null : ExpenseResponse.From(expense);
    }
}
