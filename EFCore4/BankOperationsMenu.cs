using System.Globalization;
using EFCore4.Data;
using EFCore4.Entities;
using EFCore4.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EFCore4;

internal static class BankOperationsMenu
{
    public static void Run(BankDbContext context)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("National Bank Group — operations");
            Console.WriteLine("1  Add a new Customer");
            Console.WriteLine("2  Open a new Account for a Customer");
            Console.WriteLine("3  Update Account Status");
            Console.WriteLine("4  Remove an Account from a Customer");
            Console.WriteLine("5  List all Customers (with accounts)");
            Console.WriteLine("0  Exit");
            Console.Write("Select an option: ");

            var choiceLine = Console.ReadLine();
            if (!int.TryParse(choiceLine?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var choice))
            {
                Console.WriteLine("Please enter a valid number (0–5).");
                PressAnyKeyToContinue();
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;
                case 1:
                    AddCustomer(context);
                    PressAnyKeyToContinue();
                    break;
                case 2:
                    OpenAccount(context);
                    PressAnyKeyToContinue();
                    break;
                case 3:
                    UpdateAccountStatus(context);
                    PressAnyKeyToContinue();
                    break;
                case 4:
                    RemoveCustomerAccount(context);
                    PressAnyKeyToContinue();
                    break;
                case 5:
                    ListCustomersWithAccounts(context);
                    PressAnyKeyToContinue();
                    break;
                default:
                    Console.WriteLine("Invalid option. Choose 0–5.");
                    PressAnyKeyToContinue();
                    break;
            }
        }
    }

    private static void PressAnyKeyToContinue()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(intercept: true);
    }

    private static void AddCustomer(BankDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("--- Add Customer ---");

        var fullName = ReadRequiredString("Full name", maxLen: 200);
        var nationalId = ReadRequiredString("National ID", maxLen: 64);
        var dob = ReadDateOfBirth();
        var email = ReadEmail(maxLen: 256);
        var phone = ReadRequiredString("Phone", maxLen: 32);
        var address = ReadRequiredString("Address", maxLen: 500);
        var customerType = ReadCustomerType();

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType,
        };

        try
        {
            context.Customers.Add(customer);
            context.SaveChanges();
            Console.WriteLine($"Customer added successfully. Id = {customer.Id}.");
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            context.Entry(customer).State = EntityState.Detached;
            Console.WriteLine("A customer with this National ID already exists. No changes were saved.");
        }
    }

    private static void OpenAccount(BankDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("--- Open new Account ---");

        var accountNumber = ReadRequiredString("Account number", maxLen: 32);
        var accountType = ReadAccountType();
        var branchCode = ReadRequiredString("Branch code", maxLen: 16);
        var customerId = ReadInt32("Customer Id");
        var ownership = ReadOwnershipType();

        if (!context.Branches.Any(b => b.Code == branchCode))
        {
            Console.WriteLine("Branch code not found. No account was created.");
            return;
        }

        if (!context.Customers.Any(c => c.Id == customerId))
        {
            Console.WriteLine("Customer Id not found. No account was created.");
            return;
        }

        if (context.Accounts.Any(a => a.AccountNumber == accountNumber))
        {
            Console.WriteLine("An account with this number already exists. No account was created.");
            return;
        }

        var now = DateTime.UtcNow;
        var account = new Account
        {
            AccountNumber = accountNumber,
            AccountType = accountType,
            BranchCode = branchCode,
            CurrentBalance = 0m,
            OpeningDate = now,
        };

        var link = new CustomerAccount
        {
            AccountNumber = accountNumber,
            CustomerId = customerId,
            OwnershipStartDate = now,
            OwnershipType = ownership,
            AccountStatus = AccountStatus.Active,
        };

        context.Accounts.Add(account);
        context.CustomerAccounts.Add(link);

        try
        {
            context.SaveChanges();
            Console.WriteLine("Account opened and linked to the customer successfully.");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Could not save the account: {ex.InnerException?.Message ?? ex.Message}");
            context.ChangeTracker.Clear();
        }
    }

    private static void UpdateAccountStatus(BankDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("--- Update Account Status ---");

        var accountNumber = ReadRequiredString("Account number", maxLen: 32);
        var customerId = ReadInt32("Customer Id");

        var link = context.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        {
            Console.WriteLine("No customer–account link found for this pair.");
            return;
        }

        link.AccountStatus = link.AccountStatus == AccountStatus.Active
            ? AccountStatus.Closed
            : AccountStatus.Active;

        context.SaveChanges();
        Console.WriteLine($"Account status is now {link.AccountStatus}.");
    }

    private static void RemoveCustomerAccount(BankDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("--- Remove Account from Customer ---");

        var accountNumber = ReadRequiredString("Account number", maxLen: 32);
        var customerId = ReadInt32("Customer Id");

        var link = context.CustomerAccounts.Find(customerId, accountNumber);
        if (link is null)
        {
            Console.WriteLine("No customer–account link found for this pair.");
            return;
        }

        context.CustomerAccounts.Remove(link);
        context.SaveChanges();
        Console.WriteLine("Customer–account link removed. The Account record remains in the database.");
    }

    private static void ListCustomersWithAccounts(BankDbContext context)
    {
        Console.WriteLine();
        Console.WriteLine("--- Customers and Accounts ---");

        var customers = context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
            .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("(No customers.)");
            return;
        }

        foreach (var c in customers)
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 72));
            Console.WriteLine(
                $"Id: {c.Id}  |  {c.FullName}  |  {c.CustomerType}  |  DOB: {c.DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine($"National ID: {c.NationalId}  |  Email: {c.Email}  |  Phone: {c.PhoneNumber}");
            Console.WriteLine($"Address: {c.Address}");

            if (c.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("  (No linked accounts.)");
                continue;
            }

            foreach (var ca in c.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                var a = ca.Account;
                var branchName = a.Branch?.Name ?? "(branch)";
                Console.WriteLine(
                    $"  • Account: {a.AccountNumber}  |  Type: {a.AccountType}  |  Balance: {a.CurrentBalance:F2}");
                Console.WriteLine(
                    $"    Branch: {a.BranchCode} ({branchName})  |  Opened: {a.OpeningDate:yyyy-MM-dd}");
                Console.WriteLine(
                    $"    Role: {FormatOwnership(ca.OwnershipType)}  |  Status: {ca.AccountStatus}  |  Since: {ca.OwnershipStartDate:yyyy-MM-dd}");
            }
        }

        Console.WriteLine();
        Console.WriteLine(new string('=', 72));
    }

    private static string FormatOwnership(OwnershipType t) =>
        t == OwnershipType.PrimaryHolder ? "Primary" : "CoHolder";

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        for (var inner = ex.InnerException; inner is not null; inner = inner.InnerException)
        {
            if (inner is SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
                return true;
        }

        return false;
    }

    private static string ReadRequiredString(string label, int maxLen)
    {
        while (true)
        {
            Console.Write($"{label} (max {maxLen} chars): ");
            var line = Console.ReadLine()?.Trim() ?? string.Empty;
            if (line.Length == 0)
            {
                Console.WriteLine("Value cannot be empty.");
                continue;
            }

            if (line.Length > maxLen)
            {
                Console.WriteLine($"Too long. Maximum length is {maxLen}.");
                continue;
            }

            return line;
        }
    }

    private static DateTime ReadDateOfBirth()
    {
        var minDate = DateTime.UtcNow.Date.AddYears(-150);
        var maxDate = DateTime.UtcNow.Date;

        while (true)
        {
            Console.Write("Date of birth (yyyy-MM-dd): ");
            var line = Console.ReadLine()?.Trim();
            if (!DateTime.TryParse(line, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dob))
            {
                Console.WriteLine("Invalid date. Use yyyy-MM-dd.");
                continue;
            }

            var date = dob.Date;
            if (date > maxDate)
            {
                Console.WriteLine("Date of birth cannot be in the future.");
                continue;
            }

            if (date < minDate)
            {
                Console.WriteLine("Date of birth is not plausible.");
                continue;
            }

            return date;
        }
    }

    private static string ReadEmail(int maxLen)
    {
        while (true)
        {
            Console.Write($"Email (max {maxLen} chars): ");
            var line = Console.ReadLine()?.Trim() ?? string.Empty;
            if (line.Length == 0)
            {
                Console.WriteLine("Email cannot be empty.");
                continue;
            }

            if (line.Length > maxLen)
            {
                Console.WriteLine($"Too long. Maximum length is {maxLen}.");
                continue;
            }

            var at = line.IndexOf('@');
            if (at <= 0 || at == line.Length - 1 || line.IndexOf('@', at + 1) >= 0)
            {
                Console.WriteLine("Enter a valid email address (must contain a single @ with text on both sides).");
                continue;
            }

            return line;
        }
    }

    private static CustomerType ReadCustomerType() =>
        ReadEnumByNumberChoice<CustomerType>("Customer Type");

    private static AccountType ReadAccountType() =>
        ReadEnumByNumberChoice<AccountType>("Account Type");

    private static OwnershipType ReadOwnershipType() =>
        ReadEnumByNumberChoice<OwnershipType>("Ownership role", static v =>
            v == OwnershipType.PrimaryHolder ? "Primary" : "CoHolder");

    /// <summary>
    /// Prints numbered options (1), 2), …) and reads <c>Choice:</c> as a 1-based index.
    /// </summary>
    private static T ReadEnumByNumberChoice<T>(string label, Func<T, string>? formatOption = null)
        where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        Console.WriteLine($"{label}:");
        for (var i = 0; i < values.Length; i++)
        {
            var v = values[i];
            var text = formatOption != null ? formatOption(v) : Enum.GetName(v) ?? v.ToString();
            Console.WriteLine($"  {i + 1}) {text}");
        }

        while (true)
        {
            Console.Write("Choice: ");
            var line = Console.ReadLine()?.Trim();
            if (!int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n))
            {
                Console.WriteLine("Enter a number from the list.");
                continue;
            }

            if (n >= 1 && n <= values.Length)
                return values[n - 1];

            Console.WriteLine($"Enter a number between 1 and {values.Length}.");
        }
    }

    private static int ReadInt32(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var line = Console.ReadLine()?.Trim();
            if (int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                return value;

            Console.WriteLine("Enter a valid whole number.");
        }
    }
}
