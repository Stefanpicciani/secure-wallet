using System.ComponentModel.DataAnnotations;
using SecureWallet.Domain.Categories;

namespace SecureWallet.Application.Categories;

public sealed record CategoryDto(Guid Id, string Name, string? Description, CategoryOrigin Origin)
{
    public static CategoryDto From(Category category) =>
        new(category.Id, category.Name, category.Description, category.Origin);
}

public sealed class CreateCategoryRequest
{
    [Required, StringLength(Category.NameMaxLength, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(Category.DescriptionMaxLength)]
    public string? Description { get; set; }

    /// <summary>Quem está a criar. O agente deve mandar "Agent".</summary>
    public CategoryOrigin Origin { get; set; } = CategoryOrigin.User;
}
