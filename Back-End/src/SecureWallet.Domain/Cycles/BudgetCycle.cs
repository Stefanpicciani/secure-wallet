namespace SecureWallet.Domain.Cycles;

/// <summary>
/// Um ciclo mensal de gastos. Year/Month dizem a que mês o ciclo pertence
/// (ex: 2026/07 = "Julho"), Start e End são inclusivos.
/// </summary>
public readonly record struct BudgetCycle(int Year, int Month, DateOnly Start, DateOnly End)
{
    /// <summary>Formato "yyyy-MM", usado nas rotas e no front, ex: "2026-07".</summary>
    public string Key => FormatKey(Year, Month);

    public bool Contains(DateOnly date) => date >= Start && date <= End;

    public static string FormatKey(int year, int month) => $"{year:D4}-{month:D2}";
}
