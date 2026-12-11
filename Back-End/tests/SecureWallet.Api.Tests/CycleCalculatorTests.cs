using Microsoft.Extensions.Options;
using SecureWallet.Api.Cycles;

namespace SecureWallet.Api.Tests;

public class CycleCalculatorTests
{
    private static CycleCalculator Create(int startDay = 28, DateTimeOffset? now = null) =>
        new(Options.Create(new CycleOptions { StartDay = startDay, TimeZoneId = "Europe/Lisbon" }),
            new FixedClock(now ?? new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero)));

    [Theory]
    [InlineData("2026-06-28", 2026, 7)]  // dia do salário abre o ciclo de Julho
    [InlineData("2026-07-01", 2026, 7)]
    [InlineData("2026-07-27", 2026, 7)]  // último dia de Julho
    [InlineData("2026-07-28", 2026, 8)]  // já é Agosto
    [InlineData("2026-06-27", 2026, 6)]
    [InlineData("2026-12-28", 2027, 1)]  // vira o ano
    [InlineData("2026-12-31", 2027, 1)]
    [InlineData("2027-01-15", 2027, 1)]
    [InlineData("2027-02-28", 2027, 3)]  // Fevereiro tem 28 dias
    public void ForDate_assigns_expected_cycle(string date, int expectedYear, int expectedMonth)
    {
        var cycle = Create().ForDate(DateOnly.Parse(date));

        Assert.Equal(expectedYear, cycle.Year);
        Assert.Equal(expectedMonth, cycle.Month);
        Assert.True(cycle.Contains(DateOnly.Parse(date)));
    }

    [Fact]
    public void ForMonth_july_goes_from_june_28_to_july_27()
    {
        var cycle = Create().ForMonth(2026, 7);

        Assert.Equal(new DateOnly(2026, 6, 28), cycle.Start);
        Assert.Equal(new DateOnly(2026, 7, 27), cycle.End);
        Assert.Equal("2026-07", cycle.Key);
    }

    [Fact]
    public void ForMonth_january_starts_in_previous_year()
    {
        var cycle = Create().ForMonth(2027, 1);

        Assert.Equal(new DateOnly(2026, 12, 28), cycle.Start);
        Assert.Equal(new DateOnly(2027, 1, 27), cycle.End);
    }

    [Fact]
    public void Consecutive_cycles_have_no_gaps_or_overlaps()
    {
        var calculator = Create();
        var cycle = calculator.ForMonth(2026, 1);

        for (var i = 0; i < 36; i++)
        {
            var next = calculator.ForDate(cycle.End.AddDays(1));
            Assert.Equal(cycle.End.AddDays(1), next.Start);
            cycle = next;
        }
    }

    [Fact]
    public void Current_uses_configured_time_zone()
    {
        // 27/jul 23:30 UTC já é 28/jul 00:30 em Lisboa (verão, UTC+1), logo ciclo de Agosto.
        var calculator = Create(now: new DateTimeOffset(2026, 7, 27, 23, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 7, 28), calculator.Today());
        Assert.Equal("2026-08", calculator.Current().Key);
    }

    [Fact]
    public void Start_day_1_matches_calendar_month()
    {
        var cycle = Create(startDay: 1).ForDate(new DateOnly(2026, 2, 28));

        Assert.Equal(new DateOnly(2026, 2, 1), cycle.Start);
        Assert.Equal(new DateOnly(2026, 2, 28), cycle.End);
    }

    [Theory]
    [InlineData("2026-07", true)]
    [InlineData("2026-13", false)]
    [InlineData("julho", false)]
    [InlineData(null, false)]
    public void TryParseKey_validates_format(string? key, bool expected)
    {
        Assert.Equal(expected, Create().TryParseKey(key, out _));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(29)]
    public void Invalid_start_day_is_rejected(int startDay)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(startDay));
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
