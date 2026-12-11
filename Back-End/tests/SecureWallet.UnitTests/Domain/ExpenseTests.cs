using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Common;
using SecureWallet.Domain.Cycles;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.UnitTests.Domain;

public class ExpenseTests
{
    private static readonly Category Groceries =
        Category.Create("Supermercado", null, CategoryOrigin.User, DateTimeOffset.UnixEpoch);

    private static Expense Create(decimal amount = 10m, string? currency = null, string spentAt = "2026-06-28") =>
        Expense.Create("Compras", null, amount, currency, DateOnly.Parse(spentAt), Groceries,
            ExpenseFrequency.Eventual, ExpenseSource.WhatsAppImage, " wamid.1 ", null,
            new BudgetCyclePolicy(28), DateTimeOffset.UnixEpoch);

    [Fact]
    public void Create_assigns_cycle_from_spent_date()
    {
        var expense = Create(spentAt: "2026-06-28");

        Assert.Equal(2026, expense.CycleYear);
        Assert.Equal(7, expense.CycleMonth);
        Assert.Equal("2026-07", expense.CycleKey);
    }

    [Fact]
    public void Create_defaults_currency_and_trims_source_message_id()
    {
        var expense = Create();

        Assert.Equal("EUR", expense.Currency);
        Assert.Equal("wamid.1", expense.SourceMessageId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Create_rejects_non_positive_amount(decimal amount)
    {
        Assert.Throws<DomainException>(() => Create(amount));
    }

    [Fact]
    public void Create_rounds_amount_to_cents()
    {
        Assert.Equal(10.13m, Create(10.125m).Amount);
    }
}
