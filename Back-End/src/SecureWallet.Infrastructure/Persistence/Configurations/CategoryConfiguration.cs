using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecureWallet.Domain.Categories;

namespace SecureWallet.Infrastructure.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(Category.NameMaxLength).IsRequired();
        builder.Property(c => c.NormalizedName).HasColumnName("normalized_name").HasMaxLength(Category.NameMaxLength).IsRequired();
        builder.Property(c => c.Description).HasColumnName("description").HasMaxLength(Category.DescriptionMaxLength);
        builder.Property(c => c.Origin).HasColumnName("origin").HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");

        builder.HasIndex(c => c.NormalizedName).IsUnique().HasDatabaseName("ux_categories_normalized_name");

        builder.HasData(CategorySeed.All);
    }
}
