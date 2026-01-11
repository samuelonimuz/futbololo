using Hattrick.Domain.Clubs;

namespace Hattrick.UnitTests.Application.TransferTests.SetUp;

public sealed class TestClubSetupPolicy : IClubSetupPolicy
{
    private readonly decimal _balance;
    private readonly decimal _transfer;
    private readonly decimal _wage;
    private readonly string _currency;

    public TestClubSetupPolicy(decimal balance, decimal transfer, decimal wage, string currency = "EUR")
    {
        _balance = balance;
        _transfer = transfer;
        _wage = wage;
        _currency = currency;
    }

    public ClubFinances GetInitialFinances(Tier tier)
        => ClubFinances.Create(_balance, _transfer, _wage, _currency);

    public string GetSeasonGoal(Tier tier) => "Stay up";
}