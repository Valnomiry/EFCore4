using EFCore4.Entities;
using EFCore4.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore4.Data.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(t => t.TransactionNumber);
        builder.Property(t => t.TransactionNumber).HasMaxLength(40);
        builder.Property(t => t.TransactionDate).IsRequired();
        builder.Property(t => t.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(t => t.TransactionType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(t => t.Note).HasMaxLength(500);

        builder.Property(t => t.AccountNumber).HasMaxLength(32).IsRequired();
        builder.HasIndex(t => t.TransactionDate);

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
