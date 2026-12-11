using SecureWallet.Domain.Categories;
using SecureWallet.Domain.Common;
using SecureWallet.Domain.Cycles;

namespace SecureWallet.Domain.Expenses;

public class Expense
{
    public const string DefaultCurrency = "EUR";

    // Construtor para o EF Core.
    private Expense() { }

    public Guid Id { get; private set; }

    public string Description { get; private set; } = string.Empty;

    /// <summary>Nome do estabelecimento, quando o recibo o mostra.</summary>
    public string? Merchant { get; private set; }

    public decimal Amount { get; private set; }

    /// <summary>Código ISO 4217, ex: EUR.</summary>
    public string Currency { get; private set; } = DefaultCurrency;

    /// <summary>Data em que o gasto aconteceu (data do recibo ou da mensagem).</summary>
    public DateOnly SpentAt { get; private set; }

    /// <summary>Ano do ciclo a que a despesa pertence (Janeiro começa a 28/dez do ano anterior).</summary>
    public int CycleYear { get; private set; }

    /// <summary>Mês do ciclo (1 a 12).</summary>
    public int CycleMonth { get; private set; }

    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    public ExpenseFrequency Frequency { get; private set; }

    public ExpenseSource Source { get; private set; }

    /// <summary>
    /// Id da mensagem de origem (ex: id da mensagem do WhatsApp). Único quando preenchido,
    /// garante que reprocessar a mesma mensagem não duplica a despesa.
    /// </summary>
    public string? SourceMessageId { get; private set; }

    /// <summary>URL da foto do recibo ou do áudio guardado em storage.</summary>
    public string? AttachmentUrl { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public string CycleKey => BudgetCycle.FormatKey(CycleYear, CycleMonth);

    public static Expense Create(
        string description,
        string? merchant,
        decimal amount,
        string? currency,
        DateOnly spentAt,
        Category category,
        ExpenseFrequency frequency,
        ExpenseSource source,
        string? sourceMessageId,
        string? attachmentUrl,
        BudgetCyclePolicy cyclePolicy,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("A descrição da despesa é obrigatória.");
        }

        if (amount <= 0)
        {
            throw new DomainException("O valor da despesa tem de ser maior que zero.");
        }

        var currencyCode = string.IsNullOrWhiteSpace(currency) ? DefaultCurrency : currency.Trim().ToUpperInvariant();
        if (currencyCode.Length != 3)
        {
            throw new DomainException("A moeda tem de ser um código ISO de 3 letras, ex: EUR.");
        }

        var cycle = cyclePolicy.ForDate(spentAt);

        return new Expense
        {
            Id = Guid.NewGuid(),
            Description = description.Trim(),
            Merchant = TextNormalizer.TrimToNull(merchant),
            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            Currency = currencyCode,
            SpentAt = spentAt,
            CycleYear = cycle.Year,
            CycleMonth = cycle.Month,
            CategoryId = category.Id,
            Category = category,
            Frequency = frequency,
            Source = source,
            SourceMessageId = TextNormalizer.TrimToNull(sourceMessageId),
            AttachmentUrl = TextNormalizer.TrimToNull(attachmentUrl),
            CreatedAt = createdAt
        };
    }
}
