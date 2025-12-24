namespace Hattrick.Domain.Clubs;

public sealed class ClubFinances
{
    public decimal TransferBudget { get; private set; }
    public decimal WageBudget { get; private set; } // optional now, useful later
    public void ModifyWageBudget(decimal amount)
    {
        if (WageBudget + amount < 0) throw new InvalidOperationException("Not enough wage budget.");
        WageBudget += amount;
    }
    private ClubFinances()
    {
        TransferBudget = 0;
        WageBudget = 0;
    }

    private ClubFinances(decimal transferBudget, decimal wageBudget)
    {
        if (transferBudget < 0) throw new ArgumentOutOfRangeException(nameof(transferBudget));
        if (wageBudget < 0) throw new ArgumentOutOfRangeException(nameof(wageBudget));

        TransferBudget = transferBudget;
        WageBudget = wageBudget;
    }

    public static ClubFinances Create(decimal transferBudget, decimal wageBudget = 0)
        => new ClubFinances(transferBudget, wageBudget);

    public void SpendTransfer(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        if (TransferBudget < amount) throw new InvalidOperationException("Not enough transfer budget.");
        TransferBudget -= amount;
    }

    public void AddTransferIncome(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        TransferBudget += amount;
    }
}