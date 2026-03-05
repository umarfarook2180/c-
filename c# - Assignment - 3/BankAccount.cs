
using System;
using System.Collections.Generic;

namespace BankingSystem;

public abstract class BankAccount
{
    public string AccountNumber { get; }
    public string HolderName { get; }
    public decimal Balance { get; protected set; }
    public List<Transaction> Transactions { get; } = new();

    public event TransactionHandler? OnTransaction;

    protected BankAccount(string accountNumber, string holderName, decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber)) throw new ArgumentException("Account number is required");
        if (string.IsNullOrWhiteSpace(holderName)) throw new ArgumentException("Holder name is required");
        if (openingBalance < 0) throw new ArgumentException("Opening balance cannot be negative");
        AccountNumber = accountNumber.Trim();
        HolderName = holderName.Trim();
        Balance = openingBalance;
        if (openingBalance > 0)
        {
            Transactions.Add(new Transaction
            {
                Timestamp = DateTime.Now,
                Type = TransactionType.Deposit,
                Amount = openingBalance,
                BalanceAfter = openingBalance,
                Note = "Opening balance"
            });
        }
    }

    public abstract string AccountType { get; }

    protected virtual decimal OverdraftLimit => 0m;

    public virtual bool CanWithdraw(decimal amount) => Balance - amount >= -OverdraftLimit;

    public void Deposit(decimal amount, string? note = null)
    {
        if (amount <= 0) throw new ArgumentException("Deposit amount must be positive");
        Balance += amount;
        Transactions.Add(new Transaction
        {
            Timestamp = DateTime.Now,
            Type = TransactionType.Deposit,
            Amount = amount,
            BalanceAfter = Balance,
            Note = note
        });
        Notify($"[Transaction] {HolderName} (#{AccountNumber}) deposited {amount:C}. New balance: {Balance:C}");
    }

    public void Withdraw(decimal amount, string? note = null)
    {
        if (amount <= 0) throw new ArgumentException("Withdraw amount must be positive");
        if (!CanWithdraw(amount)) throw new InvalidOperationException("Insufficient balance / overdraft limit reached");
        Balance -= amount;
        Transactions.Add(new Transaction
        {
            Timestamp = DateTime.Now,
            Type = TransactionType.Withdrawal,
            Amount = amount,
            BalanceAfter = Balance,
            Note = note
        });
        Notify($"[Transaction] {HolderName} (#{AccountNumber}) withdrew {amount:C}. New balance: {Balance:C}");
    }

    protected virtual void Notify(string message) => OnTransaction?.Invoke(message);

    protected internal void ApplySnapshot(decimal balance, List<Transaction> transactions)
    {
        Balance = balance;
        Transactions.Clear();
        Transactions.AddRange(transactions);
    }
}
