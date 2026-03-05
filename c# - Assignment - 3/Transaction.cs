
using System;

namespace BankingSystem;

public enum TransactionType { Deposit, Withdrawal }

public class Transaction
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public TransactionType Type { get; init; }
    public decimal Amount { get; init; }
    public decimal BalanceAfter { get; init; }
    public string? Note { get; init; }
}
