using SecureWallet.Application.Abstractions;
using SecureWallet.Application.Categories;
using SecureWallet.Application.Common;
using SecureWallet.Application.Cycles;
using SecureWallet.Domain.Common;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.Application.Expenses;

public interface IExpenseService
{
    /// <summary>
    /// Cria a despesa e calcula o ciclo a partir de SpentAt. Com SourceMessageId repetido
    /// devolve a despesa existente (Created = false), sem duplicar.
    /// </summary>
    Task<Result<Upserted<ExpenseDto>>> CreateAsync(CreateExpenseRequest request, CancellationToken ct);

    Task<Result<ExpenseDto>> GetAsync(Guid id, CancellationToken ct);

    /// <summary>Despesas de um ciclo "yyyy-MM". Vazio usa o ciclo vigente.</summary>
    Task<Result<IReadOnlyList<ExpenseDto>>> ListByCycleAsync(string? cycleKey, Guid? categoryId, CancellationToken ct);

    /// <summary>Totais de um ciclo, geral e por categoria.</summary>
    Task<Result<CycleSummaryDto>> SummarizeAsync(string cycleKey, CancellationToken ct);
}

public sealed class ExpenseService(
    IExpenseRepository expenses,
    ICategoryRepository categories,
    IUnitOfWork unitOfWork,
    ICycleService cycles,
    TimeProvider clock) : IExpenseService
{
    public async Task<Result<Upserted<ExpenseDto>>> CreateAsync(CreateExpenseRequest request, CancellationToken ct)
    {
        var sourceMessageId = TextNormalizer.TrimToNull(request.SourceMessageId);

        if (sourceMessageId is not null)
        {
            var duplicate = await expenses.GetBySourceMessageIdAsync(sourceMessageId, ct);
            if (duplicate is not null)
            {
                return new Upserted<ExpenseDto>(ExpenseDto.From(duplicate), Created: false);
            }
        }

        var category = await categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return CategoryErrors.NotFound(request.CategoryId);
        }

        Expense expense;
        try
        {
            expense = Expense.Create(
                request.Description,
                request.Merchant,
                request.Amount,
                request.Currency,
                request.SpentAt ?? cycles.Today(),
                category,
                request.Frequency,
                request.Source,
                sourceMessageId,
                request.AttachmentUrl,
                cycles.Policy,
                clock.GetUtcNow());
        }
        catch (DomainException ex)
        {
            return Error.Validation("expense.invalid", ex.Message);
        }

        expenses.Add(expense);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
            return new Upserted<ExpenseDto>(ExpenseDto.From(expense), Created: true);
        }
        catch (UniqueConstraintViolationException) when (sourceMessageId is not null)
        {
            // Duas execuções do agente para a mesma mensagem ao mesmo tempo: fica a primeira.
            var winner = await expenses.GetBySourceMessageIdAsync(sourceMessageId, ct);
            if (winner is null)
            {
                throw;
            }
            return new Upserted<ExpenseDto>(ExpenseDto.From(winner), Created: false);
        }
    }

    public async Task<Result<ExpenseDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var expense = await expenses.GetByIdAsync(id, ct);
        return expense is null ? ExpenseErrors.NotFound(id) : ExpenseDto.From(expense);
    }

    public async Task<Result<IReadOnlyList<ExpenseDto>>> ListByCycleAsync(string? cycleKey, Guid? categoryId, CancellationToken ct)
    {
        var cycle = cycles.Resolve(cycleKey);
        if (!cycle.IsSuccess)
        {
            return cycle.Error!;
        }

        var list = await expenses.ListByCycleAsync(cycle.Value.Year, cycle.Value.Month, categoryId, ct);
        return Result<IReadOnlyList<ExpenseDto>>.Success(list.Select(ExpenseDto.From).ToList());
    }

    public async Task<Result<CycleSummaryDto>> SummarizeAsync(string cycleKey, CancellationToken ct)
    {
        var cycle = cycles.Resolve(cycleKey);
        if (!cycle.IsSuccess)
        {
            return cycle.Error!;
        }

        var rows = await expenses.GetTotalsByCategoryAsync(cycle.Value.Year, cycle.Value.Month, ct);

        var byCategory = rows
            .OrderByDescending(r => r.Total)
            .Select(r => new CategoryTotalDto(r.CategoryId, r.CategoryName, r.Currency, r.Total, r.Count))
            .ToList();

        var totals = rows
            .GroupBy(r => r.Currency)
            .Select(g => new CurrencyTotalDto(g.Key, g.Sum(r => r.Total)))
            .OrderByDescending(t => t.Total)
            .ToList();

        return new CycleSummaryDto(cycles.ToDto(cycle.Value), rows.Sum(r => r.Count), totals, byCategory);
    }
}

public static class ExpenseErrors
{
    public static Error NotFound(Guid id) =>
        Error.NotFound("expense.not_found", $"Não existe despesa com id {id}.");
}
