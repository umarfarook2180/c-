using System;
using System.Globalization;
using System.IO;
using BankingSystem;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var repo = new Repository<BankAccount>();
        var service = new BankService(repo);

        // Seed a couple of accounts
        var a1 = service.CreateAccount("Savings", "SB1001", "Aisha Khan", 25000);
        var a2 = service.CreateAccount("Current", "CA2001", "Rohit Verma", 50000);

        // Subscribe to transaction events (UI)
        foreach (var a in service.GetAll())
        {
            a.OnTransaction += msg =>
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(msg);
                Console.ResetColor();
            };
        }

        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Select an option: ");
            var input = Console.ReadLine();
            Console.WriteLine();
            try
            {
                switch (input)
                {
                    case "1": CreateAccount(service); break;
                    case "2": DoDeposit(service); break;
                    case "3": DoWithdraw(service); break;
                    case "4": ViewAll(service); break;
                    case "5": RunAnalytics(service); break;
                    case "6": Export(service); break;
                    case "7": SaveLoad(service); break;
                    case "8": CloseAccount(service); break;
                    case "9": ViewTransactions(service); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Invalid option. Try again.\n"); break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: {ex.Message}\n");
                Console.ResetColor();
            }
        }

        Console.WriteLine("Goodbye!");
    }

    static void PrintMenu()
    {
        Console.WriteLine("=== SwiftTrust Banking (LINQ & Delegates) ===");
        Console.WriteLine("1. Create Account");
        Console.WriteLine("2. Deposit");
        Console.WriteLine("3. Withdraw");
        Console.WriteLine("4. View All Accounts");
        Console.WriteLine("5. Run Analytics (LINQ)");
        Console.WriteLine("6. Export Report (.txt) / Accounts (.json)");
        Console.WriteLine("7. Save / Load Accounts (JSON)");
        Console.WriteLine("8. Close Account");
        Console.WriteLine("9. View Transaction History");
        Console.WriteLine("0. Exit\n");
    }

    static void CreateAccount(BankService service)
    {
        Console.Write("Account Type (Savings/Current): ");
        var type = Console.ReadLine() ?? string.Empty;
        Console.Write("Account Number: ");
        var number = Console.ReadLine() ?? string.Empty;
        Console.Write("Holder Name: ");
        var name = Console.ReadLine() ?? string.Empty;
        Console.Write("Opening Balance: ");
        var balStr = Console.ReadLine();

        if (!decimal.TryParse(balStr, NumberStyles.Number, CultureInfo.InvariantCulture, out var opening))
            throw new ArgumentException("Invalid amount");

        var acc = service.CreateAccount(type, number, name, opening);
        acc.OnTransaction += msg =>
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();
        };

        Console.WriteLine("Account created successfully.\n");
    }

    static void DoDeposit(BankService service)
    {
        Console.Write("Account Number: ");
        var number = Console.ReadLine() ?? string.Empty;
        Console.Write("Amount: ");
        var amtStr = Console.ReadLine();

        if (!decimal.TryParse(amtStr, NumberStyles.Number, CultureInfo.InvariantCulture, out var amt))
            throw new ArgumentException("Invalid amount");

        service.Deposit(number, amt, "Cash deposit");
        Console.WriteLine();
    }

    static void DoWithdraw(BankService service)
    {
        Console.Write("Account Number: ");
        var number = Console.ReadLine() ?? string.Empty;
        Console.Write("Amount: ");
        var amtStr = Console.ReadLine();

        if (!decimal.TryParse(amtStr, NumberStyles.Number, CultureInfo.InvariantCulture, out var amt))
            throw new ArgumentException("Invalid amount");

        service.Withdraw(number, amt, "Cash withdrawal");
        Console.WriteLine();
    }

    static void ViewAll(BankService service)
    {
        Console.WriteLine("# | AccountNumber | Holder | Type | Balance");
        int i = 1;
        foreach (var a in service.SortByBalanceDesc())
        {
            Console.WriteLine($"{i++}. {a.AccountNumber} | {a.HolderName} | {a.AccountType} | {a.Balance:C}");
        }
        Console.WriteLine();
    }

    static void RunAnalytics(BankService service)
    {
        Console.WriteLine("High Value Accounts (> 10,000):");
        foreach (var a in service.FilterByBalance(10000))
        {
            Console.WriteLine($"- {a.HolderName} (#{a.AccountNumber}) => {a.Balance:C}");
        }
        Console.WriteLine();

        Console.WriteLine("Summary by Balance Category:");
        foreach (var g in service.GroupByBalanceCategory())
        {
            Console.WriteLine($"- {g.Category}: {g.Count}");
        }
        Console.WriteLine();
    }

    static void Export(BankService service)
    {
        Console.WriteLine("1) Export report to TXT  2) Export accounts to JSON");
        var choice = Console.ReadLine();
        Directory.CreateDirectory("exports");

        if (choice == "1")
        {
            var path = Path.Combine("exports", $"report_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            var saved = service.ExportReportToTxt(path);
            Console.WriteLine($"Report saved to: {saved}\n");
        }
        else if (choice == "2")
        {
            var path = Path.Combine("exports", $"accounts_{DateTime.Now:yyyyMMdd_HHmmss}.json");
            var saved = service.ExportAccountsToJson(path);
            Console.WriteLine($"Accounts JSON saved to: {saved}\n");
        }
        else
        {
            Console.WriteLine("Invalid choice.\n");
        }
    }

    static void SaveLoad(BankService service)
    {
        Console.WriteLine("1) Save accounts  2) Load accounts");
        var choice = Console.ReadLine();
        Directory.CreateDirectory("data");
        var path = Path.Combine("data", "accounts.json");

        if (choice == "1")
        {
            var saved = service.SaveAccounts(path);
            Console.WriteLine($"Saved to: {saved}\n");
        }
        else if (choice == "2")
        {
            // Appends loaded accounts to the current in-memory store
            service.LoadAccounts(path);
            Console.WriteLine("Loaded accounts.\n");
        }
        else
        {
            Console.WriteLine("Invalid choice.\n");
        }
    }

    static void CloseAccount(BankService service)
    {
        Console.Write("Account Number to close: ");
        var number = Console.ReadLine() ?? string.Empty;
        if (service.CloseAccount(number))
            Console.WriteLine("Account closed.\n");
        else
            Console.WriteLine("Account not found.\n");
    }

    static void ViewTransactions(BankService service)
    {
        Console.Write("Account Number: ");
        var number = Console.ReadLine() ?? string.Empty;
        var acc = service.GetByNumber(number) ?? throw new ArgumentException("Account not found");

        Console.WriteLine($"Transactions for {acc.HolderName} (#{acc.AccountNumber})");
        Console.WriteLine("Date\t\tType\tAmount\tBalanceAfter\tNote");
        foreach (var t in acc.Transactions)
        {
            Console.WriteLine($"{t.Timestamp:g}\t{t.Type}\t{t.Amount:C}\t{t.BalanceAfter:C}\t{t.Note}");
        }
        Console.WriteLine();
    }
}