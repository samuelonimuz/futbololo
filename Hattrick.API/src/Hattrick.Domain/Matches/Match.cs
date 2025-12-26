using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Matches;

public sealed class MatchId(string? id = "") : UuidEntityId(id)
{
    public static MatchId Create(string id = "") => new MatchId(id);
}

public class Match : Entity<MatchId>
{
    public ClubId HomeClubId { get; private set; }
    public ClubId AwayClubId { get; private set; }
    public bool IsPlayed { get; private set; } = false;
    public int HomeGoals { get; private set; } = 0;
    public int AwayGoals { get; private set; } = 0;
    public int RoundNumber { get; private set; }
    
    
    private Match(MatchId id, ClubId homeClubId, ClubId awayClubId, int roundNumber) : base(id)
    {
        HomeClubId = homeClubId;
        AwayClubId = awayClubId;
        RoundNumber = roundNumber;
    }

    public static Match Create(ClubId homeClubId, ClubId awayClubId, int roundNumber)
    {
        Match match = new Match(MatchId.Create(), homeClubId, awayClubId, roundNumber);
        match.ValidateState();
        return match;
    }
    
    public override void ValidateState()
    {
        if (HomeClubId is null) throw new ArgumentNullException(nameof(HomeClubId));
        if (AwayClubId is null) throw new ArgumentNullException(nameof(AwayClubId));

        if (HomeClubId == AwayClubId)
            throw new ArgumentException("Home club and away club must be different.");

        if (RoundNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(RoundNumber), "RoundNumber must be > 0.");

        if (IsPlayed == false)
        {
            if (HomeGoals != 0 || AwayGoals != 0)
                throw new InvalidOperationException("A match that is not played must have 0-0 score.");
        }

        if (HomeGoals < 0) throw new ArgumentOutOfRangeException(nameof(HomeGoals));
        if (AwayGoals < 0) throw new ArgumentOutOfRangeException(nameof(AwayGoals));
    }

    public void UpdateAfterPlayed(int homeScore, int awayScore)
    {
        IsPlayed = true;
        HomeGoals = homeScore;
        AwayGoals = awayScore;
    }
}