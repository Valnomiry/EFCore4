using EFCore4.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore4.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(a => a.AccountNumber);
        builder.Property(a => a.AccountNumber).HasMaxLength(32);
        builder.Property(a => a.CurrentBalance).HasPrecision(18, 2).IsRequired();
        builder.Property(a => a.AccountType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(a => a.OpeningDate).IsRequired();

        builder.Property(a => a.BranchCode).HasMaxLength(16).IsRequired();
        builder.HasIndex(a => a.BranchCode);

        builder.HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
