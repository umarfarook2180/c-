
namespace BankingSystem;

public sealed class CurrentAccount : BankAccount
{
    public decimal Overdraft { get; }
    public CurrentAccount(string accountNumber, string holderName, decimal openingBalance, decimal overdraft = 10000m)
        : base(accountNumber, holderName, openingBalance)
    {
        Overdraft = overdraft;
    }
    public override string AccountType => "Current";
    protected override decimal OverdraftLimit => Overdraft;
}
