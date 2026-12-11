using System.ComponentModel.DataAnnotations;
using SecureWallet.Api.Domain;

namespace SecureWallet.Api.Contracts;

public record CategoryResponse(Guid Id, string Name, string? Description, CategoryOrigin Origin)
{
    public static CategoryResponse From(Category category) =>
        new(category.Id, category.Name, category.Description, category.Origin);
}

public class CreateCategoryRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    /// <summary>Quem está a criar. O agente deve mandar "Agent".</summary>
    public CategoryOrigin Origin { get; set; } = CategoryOrigin.User;
}
