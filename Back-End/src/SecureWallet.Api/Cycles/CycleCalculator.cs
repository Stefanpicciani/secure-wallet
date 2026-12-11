using System.Globalization;
using Microsoft.Extensions.Options;

namespace SecureWallet.Api.Cycles;

public interface ICycleCalculator
{
    /// <summary>Ciclo a que uma data pertence.</summary>
    BudgetCycle ForDate(DateOnly date);

    /// <summary>Ciclo de um mês, ex: (2026, 7) devolve 28/jun/2026 a 27/jul/2026.</summary>
    BudgetCycle ForMonth(int year, int month);

    /// <summary>Dia de hoje no fuso horário configurado.</summary>
    DateOnly Today();

    /// <summary>Ciclo vigente, segundo o relógio e o fuso horário configurados.</summary>
    BudgetCycle Current();

    /// <summary>Lê "yyyy-MM". Devolve false se o texto não for válido.</summary>
    bool TryParseKey(string? key, out BudgetCycle cycle);
}

public class CycleCalculator : ICycleCalculator
{
    private readonly int _startDay;
    private readonly TimeZoneInfo _timeZone;
    private readonly TimeProvider _clock;

    public CycleCalculator(IOptions<CycleOptions> options, TimeProvider clock)
    {
        var value = options.Value;
        if (value.StartDay is < 1 or > 28)
        {
            // Até 28 todos os meses têm esse dia, assim evitamos regras para Fevereiro.
            throw new ArgumentOutOfRangeException(nameof(options), "Cycle:StartDay tem de estar entre 1 e 28.");
        }

        _startDay = value.StartDay;
        _timeZone = TimeZoneInfo.FindSystemTimeZoneById(value.TimeZoneId);
        _clock = clock;
    }

    public BudgetCycle ForDate(DateOnly date)
    {
        // Com StartDay = 1 o ciclo coincide com o mês de calendário.
        if (_startDay == 1 || date.Day < _startDay)
        {
            return ForMonth(date.Year, date.Month);
        }

        var next = new DateOnly(date.Year, date.Month, 1).AddMonths(1);
        return ForMonth(next.Year, next.Month);
    }

    public BudgetCycle ForMonth(int year, int month)
    {
        var firstOfMonth = new DateOnly(year, month, 1);

        if (_startDay == 1)
        {
            return new BudgetCycle(year, month, firstOfMonth, firstOfMonth.AddMonths(1).AddDays(-1));
        }

        var previous = firstOfMonth.AddMonths(-1);
        var start = new DateOnly(previous.Year, previous.Month, _startDay);
        var end = new DateOnly(year, month, _startDay).AddDays(-1);
        return new BudgetCycle(year, month, start, end);
    }

    public DateOnly Today()
    {
        var localNow = TimeZoneInfo.ConvertTime(_clock.GetUtcNow(), _timeZone);
        return DateOnly.FromDateTime(localNow.DateTime);
    }

    public BudgetCycle Current() => ForDate(Today());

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
