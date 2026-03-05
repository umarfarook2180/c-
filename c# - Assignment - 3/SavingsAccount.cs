
namespace BankingSystem;

public sealed class SavingsAccount : BankAccount
{
    public decimal InterestRate { get; }
    public SavingsAccount(string accountNumber, string holderName, decimal openingBalance, decimal interestRate = 0.03m)
        : base(accountNumber, holderName, openingBalance)
    {
        InterestRate = interestRate;
    }
    public override string AccountType => "Savings";
    protected override decimal OverdraftLimit => 0m;
}
