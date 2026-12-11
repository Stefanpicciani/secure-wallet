using Microsoft.Extensions.Options;
using SecureWallet.Application.Categories;
using SecureWallet.Application.Common;
using SecureWallet.Application.Cycles;
using SecureWallet.Application.Expenses;
using SecureWallet.Domain.Categories;

namespace SecureWallet.UnitTests.Application;

public class ServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new();
    private readonly CycleService _cycles;
    private readonly ExpenseService _expenses;
    private readonly CategoryService _categories;
    private readonly Category _groceries;

    public ServiceTests()
    {
        var clock = new FixedClock(Now);
        _cycles = CreateCycleService(clock);
        _expenses = new ExpenseService(_store, _store, _store, _cycles, clock);
        _categories = new CategoryService(_store, _store, clock);

        _groceries = Category.Create("Supermercado", null, CategoryOrigin.User, Now);
        _store.Categories.Add(_groceries);
    }

    private static CycleService CreateCycleService(TimeProvider clock) =>
        new(Options.Create(new CycleOptions { StartDay = 28, TimeZoneId = "Europe/Lisbon" }), clock);

    private CreateExpenseRequest Request(string? messageId = "wamid.ABC", DateOnly? spentAt = null) => new()
    {
        Description = "Compras",
        Amount = 42.37m,
        CategoryId = _groceries.Id,
        SourceMessageId = messageId,
        SpentAt = spentAt
    };

    [Fact]
    public async Task Same_source_message_twice_creates_only_one_expense()
    {
        var first = await _expenses.CreateAsync(Request(), CancellationToken.None);
        var second = await _expenses.CreateAsync(Request(), CancellationToken.None);

        Assert.True(first.Value!.Created);
        Assert.False(second.Value!.Created);
        Assert.Equal(first.Value.Value.Id, second.Value.Value.Id);
        Assert.Single(_store.Expenses);
    }

    [Fact]
    public async Task Unknown_category_returns_not_found()
    {
        var request = Request();
        request.CategoryId = Guid.NewGuid();

        var result = await _expenses.CreateAsync(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error!.Type);
        Assert.Empty(_store.Expenses);
    }

    [Fact]
    public async Task Missing_spent_date_uses_today_and_current_cycle()
    {
        var result = await _expenses.CreateAsync(Request(spentAt: null), CancellationToken.None);

        Assert.Equal(new DateOnly(2026, 12, 11), result.Value!.Value.SpentAt);
        Assert.Equal("2026-12", result.Value.Value.Cycle);
    }

    [Fact]
    public async Task Summary_groups_by_category()
    {
        await _expenses.CreateAsync(Request("a", new DateOnly(2026, 11, 28)), CancellationToken.None);
        await _expenses.CreateAsync(Request("b", new DateOnly(2026, 12, 27)), CancellationToken.None);
        await _expenses.CreateAsync(Request("c", new DateOnly(2026, 12, 28)), CancellationToken.None); // Janeiro

        var summary = await _expenses.SummarizeAsync("2026-12", CancellationToken.None);

        Assert.Equal(2, summary.Value!.ExpenseCount);
        var row = Assert.Single(summary.Value.ByCategory);
        Assert.Equal(84.74m, row.Total);
    }

    [Fact]
    public async Task Invalid_cycle_key_is_a_validation_error()
    {
        var result = await _expenses.ListByCycleAsync("julho", null, CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
    }

    [Fact]
    public async Task Creating_category_with_same_name_returns_existing()
    {
        var result = await _categories.GetOrCreateAsync(
            new CreateCategoryRequest { Name = "  SUPERMERCADO ", Origin = CategoryOrigin.Agent }, CancellationToken.None);

        Assert.False(result.Value!.Created);
        Assert.Equal(_groceries.Id, result.Value.Value.Id);
        Assert.Single(_store.Categories);
    }

    [Fact]
    public async Task Creating_new_category_marks_origin()
    {
        var result = await _categories.GetOrCreateAsync(
            new CreateCategoryRequest { Name = "Ginásio", Origin = CategoryOrigin.Agent }, CancellationToken.None);

        Assert.True(result.Value!.Created);
        Assert.Equal(CategoryOrigin.Agent, result.Value.Value.Origin);
    }

    [Fact]
    public void Current_cycle_uses_configured_time_zone()
    {
        // 27/jul 23:30 UTC já é 28/jul 00:30 em Lisboa (verão, UTC+1), logo ciclo de Agosto.
        var cycles = CreateCycleService(new FixedClock(new DateTimeOffset(2026, 7, 27, 23, 30, 0, TimeSpan.Zero)));

        Assert.Equal(new DateOnly(2026, 7, 28), cycles.Today());
        Assert.Equal("2026-08", cycles.GetCurrent().Key);
    }
}
