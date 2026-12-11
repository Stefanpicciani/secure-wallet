using System.ComponentModel.DataAnnotations;
using SecureWallet.Api.Domain;

namespace SecureWallet.Api.Contracts;

public class CreateExpenseRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Merchant { get; set; }

    [Range(typeof(decimal), "0.01", "1000000", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal Amount { get; set; }

    /// <summary>ISO 4217. Se vier vazio assume EUR.</summary>
    [StringLength(3, MinimumLength = 3)]
    public string? Currency { get; set; }

    /// <summary>Data do gasto. Se vier vazia usa o dia de hoje no fuso configurado.</summary>
    public DateOnly? SpentAt { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    public ExpenseFrequency Frequency { get; set; } = ExpenseFrequency.Eventual;

    public ExpenseSource Source { get; set; } = ExpenseSource.Manual;

    /// <summary>Id da mensagem do WhatsApp. Reenviar o mesmo id devolve a despesa já criada.</summary>
    [StringLength(200)]
    public string? SourceMessageId { get; set; }

    [Url, StringLength(2048)]
    public string? AttachmentUrl { get; set; }
}

public record ExpenseResponse(
    Guid Id,
    string Description,
    string? Merchant,
    decimal Amount,
    string Currency,
    DateOnly SpentAt,
    string Cycle,
    Guid CategoryId,
    string CategoryName,
    ExpenseFrequency Frequency,
    ExpenseSource Source,
    string? SourceMessageId,
    string? AttachmentUrl,
    DateTimeOffset CreatedAt)
{
    public static ExpenseResponse From(Expense expense) => new(
        expense.Id,
        expense.Description,
        expense.Merchant,
        expense.Amount,
        expense.Currency,
        expense.SpentAt,
        $"{expense.CycleYear:D4}-{expense.CycleMonth:D2}",
        expense.CategoryId,
        expense.Category?.Name ?? string.Empty,
        expense.Frequency,
        expense.Source,
        expense.SourceMessageId,
        expense.AttachmentUrl,
        expense.CreatedAt);
}
