using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;

namespace Hattrick.UnitTests.Application.TransferTests.SetUp;

public sealed class TestPlayerValuationPolicy : IPlayerValuationPolicy
{
    private readonly Money _fixed;
    public TestPlayerValuationPolicy(Money fixedValue) => _fixed = fixedValue;

    public Money CalculateMarketValue(PlayerPosition naturalPosition, int age, PlayerStats stats, Tier clubTier)
        => _fixed;
}