using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SecureWallet.Domain.Expenses;

namespace SecureWallet.Infrastructure.Persistence.Configurations;

internal sealed class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses", t =>
        {
            t.HasCheckConstraint("ck_expenses_amount_positive", "amount > 0");
            t.HasCheckConstraint("ck_expenses_cycle_month", "cycle_month BETWEEN 1 AND 12");
        });
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.Description).HasColumnName("description").HasMaxLength(200).IsRequired();
        builder.Property(e => e.Merchant).HasColumnName("merchant").HasMaxLength(120);
        builder.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
        builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(e => e.SpentAt).HasColumnName("spent_at");
        builder.Property(e => e.CycleYear).HasColumnName("cycle_year");
        builder.Property(e => e.CycleMonth).HasColumnName("cycle_month");
        builder.Property(e => e.CategoryId).HasColumnName("category_id");
        builder.Property(e => e.Frequency).HasColumnName("frequency").HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Source).HasColumnName("source").HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.SourceMessageId).HasColumnName("source_message_id").HasMaxLength(200);
        builder.Property(e => e.AttachmentUrl).HasColumnName("attachment_url").HasMaxLength(2048);
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");

        builder.Ignore(e => e.CycleKey);

        // Idempotência: a mesma mensagem nunca gera duas despesas. No PostgreSQL vários NULL não colidem.
        builder.HasIndex(e => e.SourceMessageId).IsUnique().HasDatabaseName("ux_expenses_source_message_id");

        // Consulta principal do dashboard: despesas de um ciclo.
        builder.HasIndex(e => new { e.CycleYear, e.CycleMonth }).HasDatabaseName("ix_expenses_cycle");

        builder.HasOne(e => e.Category)
            .WithMany()
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
