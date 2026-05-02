using EFCore4.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore4.Data.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");
        builder.HasKey(b => b.Code);
        builder.Property(b => b.Code).HasMaxLength(16);
        builder.Property(b => b.Name).HasMaxLength(200).IsRequired();
        builder.Property(b => b.Address).HasMaxLength(500).IsRequired();
        builder.Property(b => b.PhoneNumber).HasMaxLength(32).IsRequired();

        builder.HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Manager>(m => m.BranchCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
