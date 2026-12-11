using Microsoft.Extensions.Options;
using SecureWallet.Application.Common;
using SecureWallet.Domain.Cycles;

namespace SecureWallet.Application.Cycles;

public interface ICycleService
{
    BudgetCyclePolicy Policy { get; }

    /// <summary>Dia de hoje no fuso horário configurado.</summary>
    DateOnly Today();

    BudgetCycle CurrentCycle();

    /// <summary>Lê "yyyy-MM". Vazio devolve o ciclo vigente.</summary>
    Result<BudgetCycle> Resolve(string? key);

    CycleDto GetCurrent();
    CycleDto GetForDate(DateOnly date);
    Result<CycleDto> GetByKey(string key);
    CycleDto ToDto(BudgetCycle cycle);
}

public sealed class CycleService : ICycleService
{
    private readonly TimeZoneInfo _timeZone;
    private readonly TimeProvider _clock;

    public CycleService(IOptions<CycleOptions> options, TimeProvider clock)
    {
        Policy = new BudgetCyclePolicy(options.Value.StartDay);
        _timeZone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.TimeZoneId);
        _clock = clock;
    }

    public BudgetCyclePolicy Policy { get; }

    public DateOnly Today()
    {
        var localNow = TimeZoneInfo.ConvertTime(_clock.GetUtcNow(), _timeZone);
        return DateOnly.FromDateTime(localNow.DateTime);
    }

    public BudgetCycle CurrentCycle() => Policy.ForDate(Today());

    public Result<BudgetCycle> Resolve(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return CurrentCycle();
        }

        return Policy.TryParseKey(key, out var cycle)
            ? cycle
            : CycleErrors.InvalidKey(key);
    }

    public CycleDto GetCurrent() => ToDto(CurrentCycle());

    public CycleDto GetForDate(DateOnly date) => ToDto(Policy.ForDate(date));

    public Result<CycleDto> GetByKey(string key)
    {
        var cycle = Resolve(key);
        return cycle.IsSuccess ? ToDto(cycle.Value) : cycle.Error!;
    }

    public CycleDto ToDto(BudgetCycle cycle) =>
        new(cycle.Key, cycle.Year, cycle.Month, cycle.Start, cycle.End, cycle == CurrentCycle());
}

public static class CycleErrors
{
    public static Error InvalidKey(string? key) =>
        Error.Validation("cycle.invalid_key", $"Ciclo '{key}' inválido. Formato esperado yyyy-MM, ex: 2026-07.");
}
