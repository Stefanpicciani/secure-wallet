using SecureWallet.Domain.Common;

namespace SecureWallet.Domain.Categories;

public class Category
{
    public const int NameMaxLength = 80;
    public const int DescriptionMaxLength = 300;

    // Construtor para o EF Core.
    private Category() { }

    public Guid Id { get; private set; }

    /// <summary>Nome como é mostrado na aplicação, ex: "Supermercado".</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Nome sem acentos, minúsculas e sem espaços extra. Único na base de dados,
    /// assim "Saúde" e "saude" são a mesma categoria e o agente não cria duplicados.
    /// </summary>
    public string NormalizedName { get; private set; } = string.Empty;

    /// <summary>Texto curto que ajuda o agente a decidir se um gasto encaixa aqui.</summary>
    public string? Description { get; private set; }

    public CategoryOrigin Origin { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static Category Create(string name, string? description, CategoryOrigin origin, DateTimeOffset createdAt)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length < 2 || trimmed.Length > NameMaxLength)
        {
            throw new DomainException($"O nome da categoria tem de ter entre 2 e {NameMaxLength} caracteres.");
        }

        return new Category
        {
            Id = Guid.NewGuid(),
            Name = trimmed,
            NormalizedName = TextNormalizer.NormalizeName(trimmed),
            Description = TextNormalizer.TrimToNull(description),
            // Seed é reservado às categorias iniciais.
            Origin = origin == CategoryOrigin.Seed ? CategoryOrigin.User : origin,
            CreatedAt = createdAt
        };
    }
}
