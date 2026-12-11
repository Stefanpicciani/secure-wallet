namespace SecureWallet.Application.Cycles;

public sealed record CycleDto(string Key, int Year, int Month, DateOnly Start, DateOnly End, bool IsCurrent);

public sealed record CategoryTotalDto(Guid CategoryId, string CategoryName, string Currency, decimal Total, int Count);

public sealed record CurrencyTotalDto(string Currency, decimal Total);

public sealed record CycleSummaryDto(
    CycleDto Cycle,
    int ExpenseCount,
    IReadOnlyList<CurrencyTotalDto> Totals,
    IReadOnlyList<CategoryTotalDto> ByCategory);
