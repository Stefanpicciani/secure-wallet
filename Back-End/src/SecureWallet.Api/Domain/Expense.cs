namespace SecureWallet.Api.Domain;

public class Expense
{
    public Guid Id { get; set; }

    public string Description { get; set; } = string.Empty;

    /// <summary>Nome do estabelecimento, quando o recibo o mostra.</summary>
    public string? Merchant { get; set; }

    public decimal Amount { get; set; }

    /// <summary>Código ISO 4217, ex: EUR.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Data em que o gasto aconteceu (data do recibo ou da mensagem).</summary>
    public DateOnly SpentAt { get; set; }

    /// <summary>Ano do ciclo mensal (ciclo de Janeiro começa a 28 de Dezembro do ano anterior).</summary>
    public int CycleYear { get; set; }

    /// <summary>Mês do ciclo (1 a 12). Calculado a partir de SpentAt pelo CycleCalculator.</summary>
    public int CycleMonth { get; set; }

    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public ExpenseFrequency Frequency { get; set; } = ExpenseFrequency.Eventual;

    public ExpenseSource Source { get; set; } = ExpenseSource.Manual;

    /// <summary>
    /// Id da mensagem de origem (ex: id da mensagem do WhatsApp). Único quando preenchido,
    /// garante que reprocessar a mesma mensagem não duplica a despesa.
    /// </summary>
    public string? SourceMessageId { get; set; }

    /// <summary>URL da foto do recibo ou do áudio guardado em storage.</summary>
    public string? AttachmentUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}

public enum ExpenseFrequency
{
    Eventual = 0,
    Recurring = 1
}

public enum ExpenseSource
{
    Manual = 0,
    WhatsAppText = 1,
    WhatsAppImage = 2,
    WhatsAppAudio = 3
}
