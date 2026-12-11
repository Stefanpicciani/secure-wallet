using SecureWallet.Api.Cycles;

namespace SecureWallet.Api.Contracts;

public record CycleResponse(string Key, int Year, int Month, DateOnly Start, DateOnly End, bool IsCurrent)
{
    public static CycleResponse From(BudgetCycle cycle, BudgetCycle current) =>
        new(cycle.Key, cycle.Year, cycle.Month, cycle.Start, cycle.End, cycle == current);
}

public record CategoryTotalResponse(Guid CategoryId, string CategoryName, string Currency, decimal Total, int Count);

public record CycleSummaryResponse(
    CycleResponse Cycle,
    int ExpenseCount,
    IReadOnlyList<CurrencyTotalResponse> Totals,
    IReadOnlyList<CategoryTotalResponse> ByCategory);

public record CurrencyTotalResponse(string Currency, decimal Total);
