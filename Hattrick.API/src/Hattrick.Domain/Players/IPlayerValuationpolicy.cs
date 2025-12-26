using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;

namespace Hattrick.Domain.Players;


public interface IPlayerValuationPolicy
{
    Money CalculateMarketValue(PlayerPosition position, int age, PlayerStats stats, Tier clubTier);
}