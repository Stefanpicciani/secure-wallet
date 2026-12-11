namespace SecureWallet.Api.Cycles;

/// <summary>
/// Um ciclo mensal de gastos. Year/Month dizem a que mês o ciclo pertence
/// (ex: 2026/07 = "Julho"), Start e End são inclusivos.
/// </summary>
public readonly record struct BudgetCycle(int Year, int Month, DateOnly Start, DateOnly End)
{
    /// <summary>Formato "yyyy-MM", usado nas rotas e no front, ex: "2026-07".</summary>
    public string Key => $"{Year:D4}-{Month:D2}";

    public bool Contains(DateOnly date) => date >= Start && date <= End;
}
