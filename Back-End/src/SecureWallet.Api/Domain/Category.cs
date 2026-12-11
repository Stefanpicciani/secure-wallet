namespace SecureWallet.Api.Domain;

public class Category
{
    public Guid Id { get; set; }

    /// <summary>Nome como é mostrado na aplicação, ex: "Supermercado".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Nome em minúsculas, sem acentos e sem espaços extra. Tem índice único,
    /// assim "Saúde" e "saude" são a mesma categoria e o agente não cria duplicados.
    /// </summary>
    public string NormalizedName { get; set; } = string.Empty;

    /// <summary>Texto curto que ajuda o agente a decidir se um gasto encaixa aqui.</summary>
    public string? Description { get; set; }

    public CategoryOrigin Origin { get; set; } = CategoryOrigin.User;

    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}

public enum CategoryOrigin
{
    Seed = 0,
    User = 1,
    Agent = 2
}
