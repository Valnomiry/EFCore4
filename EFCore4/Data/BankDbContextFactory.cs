using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFCore4.Data;

public class BankDbContextFactory : IDesignTimeDbContextFactory<BankDbContext>
{
    public BankDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BankDbContext>();
        ConfigureProvider(optionsBuilder);
        return new BankDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Connection string: <c>BANK_DB_CONNECTION</c>, or the default below.
    /// </summary>
    internal static void ConfigureProvider(DbContextOptionsBuilder<BankDbContext> optionsBuilder)
    {
        var connectionString = Environment.GetEnvironmentVariable("BANK_DB_CONNECTION")
            ?? "Server=.;Database=NationalBankGroup;Trusted_Connection=True;TrustServerCertificate=True;";

        optionsBuilder.UseSqlServer(connectionString);
    }
}
