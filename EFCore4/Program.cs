using EFCore4;
using EFCore4.Data;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<BankDbContext>();
BankDbContextFactory.ConfigureProvider(options);

using var context = new BankDbContext(options.Options);

context.Database.Migrate();
BankDataSeeder.Seed(context);

Console.WriteLine("National Bank Group — data layer ready.");
BankOperationsMenu.Run(context);
