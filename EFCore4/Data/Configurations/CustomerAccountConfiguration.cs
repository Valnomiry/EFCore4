using EFCore4.Entities;
using EFCore4.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore4.Data.Configurations;

public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.ToTable("CustomerAccounts");
        builder.HasKey(ca => new { ca.CustomerId, ca.AccountNumber });
        builder.Property(ca => ca.AccountNumber).HasMaxLength(32);
        builder.Property(ca => ca.OwnershipStartDate).IsRequired();
        builder.Property(ca => ca.OwnershipType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(ca => ca.AccountStatus)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasOne(ca => ca.Customer)
            .WithMany(c => c.CustomerAccounts)
            .HasForeignKey(ca => ca.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ca => ca.Account)
            .WithMany(a => a.CustomerAccounts)
            .HasForeignKey(ca => ca.AccountNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
