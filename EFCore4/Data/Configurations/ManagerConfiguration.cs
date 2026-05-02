using EFCore4.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore4.Data.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FullName).HasMaxLength(200).IsRequired();
        builder.Property(m => m.Email).HasMaxLength(256).IsRequired();
        builder.Property(m => m.PhoneNumber).HasMaxLength(32).IsRequired();
        builder.Property(m => m.HireDate).IsRequired();

        builder.Property(m => m.BranchCode).HasMaxLength(16).IsRequired();
        builder.HasIndex(m => m.BranchCode).IsUnique();
    }
}
