using System.Globalization;
using SecureWallet.Domain.Common;

namespace SecureWallet.Domain.Cycles;

/// <summary>
/// Regra do ciclo mensal. Com StartDay = 28 o ciclo de Julho vai de 28/jun a 27/jul
/// (inclusive) e 28/jul já pertence a Agosto. Não depende de relógio nem de fuso horário.
/// </summary>
public sealed class BudgetCyclePolicy
{
    public const int DefaultStartDay = 28;

    public BudgetCyclePolicy(int startDay = DefaultStartDay)
    {
        // Até 28 todos os meses têm esse dia, assim evitamos regras para Fevereiro.
        if (startDay is < 1 or > 28)
        {
            throw new DomainException("O dia de início do ciclo tem de estar entre 1 e 28.");
        }

        StartDay = startDay;
    }

    public int StartDay { get; }

    public BudgetCycle ForDate(DateOnly date)
    {
        // Com StartDay = 1 o ciclo coincide com o mês de calendário.
        if (StartDay == 1 || date.Day < StartDay)
        {
            return ForMonth(date.Year, date.Month);
        }

        var next = new DateOnly(date.Year, date.Month, 1).AddMonths(1);
        return ForMonth(next.Year, next.Month);
    }

    public BudgetCycle ForMonth(int year, int month)
    {
        var firstOfMonth = new DateOnly(year, month, 1);

        if (StartDay == 1)
        {
            return new BudgetCycle(year, month, firstOfMonth, firstOfMonth.AddMonths(1).AddDays(-1));
        }

        var previous = firstOfMonth.AddMonths(-1);
        var start = new DateOnly(previous.Year, previous.Month, StartDay);
        var end = new DateOnly(year, month, StartDay).AddDays(-1);
        return new BudgetCycle(year, month, start, end);
    }

    /// <summary>Lê "yyyy-MM". Devolve false se o texto não for válido.</summary>
    public bool TryParseKey(string? key, out BudgetCycle cycle)
    {
        cycle = default;
        if (!DateOnly.TryParseExact(key, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return false;
        }

        cycle = ForMonth(parsed.Year, parsed.Month);
        return true;
    }
}
