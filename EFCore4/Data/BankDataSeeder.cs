using EFCore4.Entities;
using EFCore4.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCore4.Data;

public static class BankDataSeeder
{
    public static void Seed(BankDbContext context)
    {
        if (context.Branches.Any())
            return;

        var branches = new[]
        {
            new Branch
            {
                Code = "NB-CAI-01",
                Name = "Cairo Downtown",
                Address = "15 Tahrir Square, Cairo",
                PhoneNumber = "+20 2 2390 1001",
            },
            new Branch
            {
                Code = "NB-ALX-02",
                Name = "Alexandria Corniche",
                Address = "88 El Corniche Rd, Alexandria",
                PhoneNumber = "+20 3 481 2200",
            },
            new Branch
            {
                Code = "NB-GIZ-03",
                Name = "Giza Pyramids Road",
                Address = "200 Haram St, Giza",
                PhoneNumber = "+20 2 3387 9000",
            },
            new Branch
            {
                Code = "NB-LUX-04",
                Name = "Luxor East Bank",
                Address = "7 Khaled Ibn El Walid St, Luxor",
                PhoneNumber = "+20 95 228 1100",
            },
        };

        var managers = new[]
        {
            new Manager
            {
                FullName = "Nour El-Din Hassan",
                Email = "n.hassan@nationalbankgroup.example",
                PhoneNumber = "+20 100 111 2233",
                HireDate = new DateTime(2018, 3, 12),
                Branch = branches[0],
            },
            new Manager
            {
                FullName = "Layla Farouk",
                Email = "l.farouk@nationalbankgroup.example",
                PhoneNumber = "+20 100 222 3344",
                HireDate = new DateTime(2019, 7, 1),
                Branch = branches[1],
            },
            new Manager
            {
                FullName = "Karim Soliman",
                Email = "k.soliman@nationalbankgroup.example",
                PhoneNumber = "+20 100 333 4455",
                HireDate = new DateTime(2016, 11, 20),
                Branch = branches[2],
            },
            new Manager
            {
                FullName = "Mariam Awad",
                Email = "m.awad@nationalbankgroup.example",
                PhoneNumber = "+20 100 444 5566",
                HireDate = new DateTime(2021, 1, 5),
                Branch = branches[3],
            },
        };

        foreach (var b in branches)
        {
            var m = managers.First(x => x.Branch == b);
            b.Manager = m;
        }

        context.Branches.AddRange(branches);
        context.SaveChanges();

        var customers = new[]
        {
            new Customer
            {
                FullName = "Omar Khaled",
                Email = "omar.khaled@example.com",
                PhoneNumber = "+20 100 500 6001",
                Address = "42 Zamalek St, Cairo",
                DateOfBirth = new DateTime(1990, 5, 21),
                NationalId = "29905211456789",
                CustomerType = CustomerType.Individual,
            },
            new Customer
            {
                FullName = "Sara Mostafa",
                Email = "sara.mostafa@example.com",
                PhoneNumber = "+20 100 500 6002",
                Address = "9 Smouha, Alexandria",
                DateOfBirth = new DateTime(1987, 11, 3),
                NationalId = "28711034567890",
                CustomerType = CustomerType.Individual,
            },
            new Customer
            {
                FullName = "Delta Trading LLC",
                Email = "accounts@deltatrading.example",
                PhoneNumber = "+20 2 2755 8800",
                Address = "Industrial Zone B, 6th October City",
                DateOfBirth = new DateTime(2010, 4, 15),
                NationalId = "CR-882934-EG",
                CustomerType = CustomerType.Business,
            },
            new Customer
            {
                FullName = "Hassan Ibrahim",
                Email = "h.ibrahim@example.com",
                PhoneNumber = "+20 100 500 6003",
                Address = "3 Karnak Ave, Luxor",
                DateOfBirth = new DateTime(1995, 2, 14),
                NationalId = "29502149876543",
                CustomerType = CustomerType.Individual,
            },
        };

        context.Customers.AddRange(customers);
        context.SaveChanges();

        var omar = customers[0];
        var sara = customers[1];
        var delta = customers[2];
        var hassan = customers[3];

        var accounts = new[]
        {
            new Account
            {
                AccountNumber = "EG-1002003004001",
                CurrentBalance = 0,
                AccountType = AccountType.Savings,
                OpeningDate = new DateTime(2023, 1, 10),
                BranchCode = branches[0].Code,
            },
            new Account
            {
                AccountNumber = "EG-1002003004002",
                CurrentBalance = 0,
                AccountType = AccountType.Current,
                OpeningDate = new DateTime(2024, 6, 1),
                BranchCode = branches[1].Code,
            },
            new Account
            {
                AccountNumber = "EG-1002003004003",
                CurrentBalance = 0,
                AccountType = AccountType.Business,
                OpeningDate = new DateTime(2022, 9, 18),
                BranchCode = branches[2].Code,
            },
            new Account
            {
                AccountNumber = "EG-1002003004004",
                CurrentBalance = 0,
                AccountType = AccountType.Savings,
                OpeningDate = new DateTime(2024, 2, 20),
                BranchCode = branches[1].Code,
            },
            new Account
            {
                AccountNumber = "EG-1002003004005",
                CurrentBalance = 0,
                AccountType = AccountType.Savings,
                OpeningDate = new DateTime(2023, 8, 5),
                BranchCode = branches[3].Code,
            },
        };

        context.Accounts.AddRange(accounts);
        context.SaveChanges();

        var joint = accounts[2];
        var omarSecondBranch = accounts[3];

        var links = new[]
        {
            new CustomerAccount
            {
                CustomerId = omar.Id,
                AccountNumber = accounts[0].AccountNumber,
                OwnershipStartDate = accounts[0].OpeningDate,
                OwnershipType = OwnershipType.PrimaryHolder,
                AccountStatus = AccountStatus.Active,
            },
            new CustomerAccount
            {
                CustomerId = sara.Id,
                AccountNumber = accounts[1].AccountNumber,
                OwnershipStartDate = accounts[1].OpeningDate,
                OwnershipType = OwnershipType.PrimaryHolder,
                AccountStatus = AccountStatus.Active,
            },
            new CustomerAccount
            {
                CustomerId = delta.Id,
                AccountNumber = joint.AccountNumber,
                OwnershipStartDate = joint.OpeningDate,
                OwnershipType = OwnershipType.PrimaryHolder,
                AccountStatus = AccountStatus.Active,
            },
            new CustomerAccount
            {
                CustomerId = omar.Id,
                AccountNumber = joint.AccountNumber,
                OwnershipStartDate = joint.OpeningDate.AddDays(1),
                OwnershipType = OwnershipType.CoHolder,
                AccountStatus = AccountStatus.Active,
            },
            new CustomerAccount
            {
                CustomerId = omar.Id,
                AccountNumber = omarSecondBranch.AccountNumber,
                OwnershipStartDate = omarSecondBranch.OpeningDate,
                OwnershipType = OwnershipType.PrimaryHolder,
                AccountStatus = AccountStatus.Active,
            },
            new CustomerAccount
            {
                CustomerId = hassan.Id,
                AccountNumber = accounts[4].AccountNumber,
                OwnershipStartDate = accounts[4].OpeningDate,
                OwnershipType = OwnershipType.PrimaryHolder,
                AccountStatus = AccountStatus.Active,
            },
        };

        context.CustomerAccounts.AddRange(links);
        context.SaveChanges();

        var transactions = new List<Transaction>
        {
            NewTx("TXN-2024-000001", accounts[0], new DateTime(2023, 1, 10), 5000, TransactionType.Deposit, "Opening deposit"),
            NewTx("TXN-2024-000002", accounts[0], new DateTime(2023, 2, 1), 250, TransactionType.Withdrawal, "ATM withdrawal"),
            NewTx("TXN-2024-000003", accounts[1], new DateTime(2024, 6, 1), 12000, TransactionType.Deposit, "Salary deposit"),
            NewTx("TXN-2024-000004", accounts[1], new DateTime(2024, 6, 15), 800, TransactionType.Payment, "Utility bill payment"),
            NewTx("TXN-2024-000005", joint, new DateTime(2022, 9, 18), 75000, TransactionType.Deposit, "Business capital deposit"),
            NewTx("TXN-2024-000006", joint, new DateTime(2023, 1, 5), 5000, TransactionType.Withdrawal, "Supplier payment"),
            NewTx("TXN-2024-000007", joint, new DateTime(2023, 3, 10), 2000, TransactionType.Transfer, "Outgoing transfer"),
            NewTx("TXN-2024-000008", omarSecondBranch, new DateTime(2024, 2, 20), 3000, TransactionType.Deposit, "Transfer from external bank"),
            NewTx("TXN-2024-000009", omarSecondBranch, new DateTime(2024, 3, 1), 150, TransactionType.Payment, "Card payment"),
            NewTx("TXN-2024-000010", accounts[4], new DateTime(2023, 8, 5), 4000, TransactionType.Deposit, "Cash deposit"),
        };

        context.Transactions.AddRange(transactions);
        context.SaveChanges();

        foreach (var account in accounts)
        {
            var deltaBalance = transactions
                .Where(t => t.AccountNumber == account.AccountNumber)
                .Sum(t => BalanceDelta(t.TransactionType, t.Amount));

            account.CurrentBalance = deltaBalance;
        }

        context.SaveChanges();
    }

    private static Transaction NewTx(
        string number,
        Account account,
        DateTime date,
        decimal amount,
        TransactionType type,
        string? note)
    {
        return new Transaction
        {
            TransactionNumber = number,
            TransactionDate = date,
            Amount = amount,
            TransactionType = type,
            Note = note,
            AccountNumber = account.AccountNumber,
        };
    }

    public static decimal BalanceDelta(TransactionType type, decimal amount)
    {
        var abs = Math.Abs(amount);
        return type switch
        {
            TransactionType.Deposit => abs,
            TransactionType.Withdrawal or TransactionType.Payment or TransactionType.Transfer => -abs,
            _ => 0,
        };
    }
}
