using System.Diagnostics.CodeAnalysis;
using Hattrick.Domain.Finances;

namespace Hattrick.Domain.Clubs;

public sealed class ClubFinances
{
    public Money Balance { get; private set; } 
    public Money TransferBudget { get; private set; } 
    public Money WageBudget { get; private set; }  

    [ExcludeFromCodeCoverage]
    private ClubFinances() { }

    private ClubFinances(Money balance, Money transferBudget, Money wageBudget)
    {
        Balance = balance;
        TransferBudget = transferBudget;
        WageBudget = wageBudget;
    }

    public static ClubFinances Create(decimal initialBalance, decimal transferBudget, decimal wageBudget,
        string currency = "EUR")
    {
        ClubFinances finances = new ClubFinances(
            new Money(initialBalance, currency),
            new Money(transferBudget, currency),
            new Money(wageBudget, currency)
        );
        ValidateState(finances.Balance, finances.TransferBudget, finances.WageBudget);
        return finances;
    }

    public void AddBalance(Money amount)
    {
        if (amount.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        Balance += amount;
    }
    

    public void SpendTransfer(Money amount)
    {
        if (amount.Amount < 0) throw new ArgumentException("Amount must be positive.");
        if (amount.Currency != TransferBudget.Currency) throw new InvalidOperationException("Currency mismatch.");
        if (amount.Amount > TransferBudget.Amount) throw new InvalidOperationException("Insufficient transfer budget.");

        TransferBudget = new Money(TransferBudget.Amount - amount.Amount, TransferBudget.Currency);
        Balance = new Money(Balance.Amount - amount.Amount, Balance.Currency);
    }
    
    public void SpendWage(Money amount)
    {
        if (amount.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount.Currency != WageBudget.Currency) throw new InvalidOperationException("Currency mismatch.");
        if (WageBudget.Amount < amount.Amount) throw new InvalidOperationException("Not enough wage budget.");
        if (Balance.Amount < amount.Amount) throw new InvalidOperationException("Not enough balance.");

        WageBudget = WageBudget - amount;
        Balance = Balance - amount;
    }
    
    public void AddWageBudget(Money amount)
    {
        if (amount.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (amount.Currency != WageBudget.Currency) throw new InvalidOperationException("Currency mismatch.");

        WageBudget = WageBudget + amount;
        Balance = Balance + amount;
    }

    public void ReceiveTransfer(Money amount)
    {
        if (amount.Amount < 0) throw new ArgumentException("Amount must be positive.");
        if (amount.Currency != TransferBudget.Currency) throw new InvalidOperationException("Currency mismatch.");

        TransferBudget = new Money(TransferBudget.Amount + amount.Amount, TransferBudget.Currency);
        Balance = new Money(Balance.Amount + amount.Amount, Balance.Currency);
    }
    
    private static void ValidateState(Money balance, Money transferBudget, Money wageBudget)
    {
        if (balance.Amount < 0) throw new ArgumentOutOfRangeException(nameof(balance));
        if (transferBudget.Amount < 0) throw new ArgumentOutOfRangeException(nameof(transferBudget));
        if (wageBudget.Amount < 0) throw new ArgumentOutOfRangeException(nameof(wageBudget));

        if (balance.Currency != transferBudget.Currency || balance.Currency != wageBudget.Currency)
            throw new InvalidOperationException("Currency mismatch.");
    }
}