
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace BankingSystem;

public class BankService
{
    private readonly IRepository<BankAccount> _repo;

    public BankService(IRepository<BankAccount> repo)
    {
        _repo = repo;
    }

    public BankAccount CreateAccount(string accountType, string accountNumber, string holderName, decimal openingBalance)
    {
        if (GetByNumber(accountNumber) != null)
            throw new InvalidOperationException("Account number already exists");

        BankAccount account = accountType.Trim().ToLower() switch
        {
            "savings" => new SavingsAccount(accountNumber, holderName, openingBalance),
            "current" => new CurrentAccount(accountNumber, holderName, openingBalance),
            _ => throw new ArgumentException("Invalid account type. Use 'Savings' or 'Current'.")
        };
        _repo.Add(account);
        return account;
    }

    public BankAccount? GetByNumber(string accountNumber) =>
        _repo.Find(a => a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();

    public IEnumerable<BankAccount> GetAll() => _repo.GetAll();

    public void Deposit(string accountNumber, decimal amount, string? note = null)
    {
        var acc = GetByNumber(accountNumber) ?? throw new ArgumentException("Account not found");
        acc.Deposit(amount, note);
    }

    public void Withdraw(string accountNumber, decimal amount, string? note = null)
    {
        var acc = GetByNumber(accountNumber) ?? throw new ArgumentException("Account not found");
        acc.Withdraw(amount, note);
    }

    public bool CloseAccount(string accountNumber)
    {
        return _repo.Remove(a => a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase));
    }

    // LINQ analytics
    public IEnumerable<BankAccount> FilterByBalance(decimal minBalance) =>
        _repo.Find(a => a.Balance > minBalance).OrderByDescending(a => a.Balance);

    public IEnumerable<BankAccount> SortByHolderName() => _repo.GetAll().OrderBy(a => a.HolderName);

    public IEnumerable<BankAccount> SortByBalanceDesc() => _repo.GetAll().OrderByDescending(a => a.Balance);

    public IEnumerable<(string Category, int Count)> GroupByBalanceCategory()
    {
        return _repo.GetAll()
            .GroupBy(a => a.Balance switch
            {
                < 10000m => "Low Balance (< 10,000)",
                >= 10000m and <= 50000m => "Mid Balance (10,000–50,000)",
                > 50000m => "High Balance (> 50,000)"
            })
            .Select(g => (g.Key, g.Count()))
            .OrderBy(g => g.Key);
    }

    // Export to TXT (report)
    public string ExportReportToTxt(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("SwiftTrust Bank - Accounts Report");
        sb.AppendLine(new string('-', 40));
        foreach (var a in SortByBalanceDesc())
        {
            sb.AppendLine($"{a.HolderName} | #{a.AccountNumber} | {a.AccountType} | Balance: {a.Balance:C}");
        }
        sb.AppendLine();
        sb.AppendLine("Summary by Balance Category:");
        foreach (var (Category, Count) in GroupByBalanceCategory())
        {
            sb.AppendLine($"- {Category}: {Count}");
        }
        File.WriteAllText(filePath, sb.ToString());
        return filePath;
    }

    // Export accounts to JSON (list)
    public string ExportAccountsToJson(string filePath)
    {
        var serializable = _repo.GetAll().Select(ToSerializable).ToList();
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(serializable, options));
        return filePath;
    }

    // Save/Load accounts (persistence)
    public string SaveAccounts(string filePath) => ExportAccountsToJson(filePath);

    public void LoadAccounts(string filePath)
    {
        if (!File.Exists(filePath)) throw new FileNotFoundException(filePath);
        var json = File.ReadAllText(filePath);
        var list = JsonSerializer.Deserialize<List<SerializableAccount>>(json) ?? new();

        foreach (var acc in list)
        {
            BankAccount domain = acc.AccountType.ToLower() switch
            {
                "savings" => new SavingsAccount(acc.AccountNumber, acc.HolderName, 0),
                "current" => new CurrentAccount(acc.AccountNumber, acc.HolderName, 0),
                _ => new SavingsAccount(acc.AccountNumber, acc.HolderName, 0)
            };
            var txs = new List<Transaction>();
            foreach (var t in acc.Transactions)
            {
                if (!Enum.TryParse<TransactionType>(t.Type, out var typ)) typ = TransactionType.Deposit;
                txs.Add(new Transaction
                {
                    Timestamp = DateTime.Parse(t.Timestamp),
                    Type = typ,
                    Amount = t.Amount,
                    BalanceAfter = t.BalanceAfter,
                    Note = t.Note
                });
            }
            domain.ApplySnapshot(acc.Balance, txs);
            _repo.Add(domain);
        }
    }

    private static SerializableAccount ToSerializable(BankAccount a)
    {
        var serializable = new SerializableAccount
        {
            AccountNumber = a.AccountNumber,
            HolderName = a.HolderName,
            AccountType = a.AccountType,
            Balance = a.Balance,
        };
        foreach (var t in a.Transactions)
        {
            serializable.Transactions.Add(new SerializableTransaction
            {
                Timestamp = t.Timestamp.ToString("o"),
                Type = t.Type.ToString(),
                Amount = t.Amount,
                BalanceAfter = t.BalanceAfter,
                Note = t.Note
            });
        }
        return serializable;
    }
}
