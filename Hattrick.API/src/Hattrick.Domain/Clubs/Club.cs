using Domaincrafters.Domain;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Clubs;

public sealed class ClubId(string? id = "") : UuidEntityId(id)
{
    private ClubId() : this(default!)
    {
        
    }
    
    public static ClubId Create(string id = "") => new ClubId(id);
}

public enum Tier
{
    SS,
    S,
    A,
    B,
    C,
    D,
}

public class Club : Entity<ClubId>
{
    public string Name { get; private set; }
    public string ShieldUrl { get; private set; }
    public LeagueId LeagueId { get; private set; }
    public Tier Tier { get; private set; }
    public string tShirtColor { get; private set; }
    public int PlayerCount { get; private set; }
    public string StadiumName { get; private set; }
    public bool IsBackgroundClub { get; private set; }
    public Lineup? CurrentLineup { get; private set; } = null;
    
    public ClubFinances Finances { get; private set; } = ClubFinances.Create(0m, 0m);
    public string SeasonGoal { get; private set; } = string.Empty;

    private Club() : base(default!)
    {
        
    }
     // TODO: Add budget and budget management later
    public Club(ClubId id,
                string name,
                string shieldUrl,
                LeagueId leagueId,
                Tier tier,
                string tShirtColor,
                string stadiumName,
                bool isBackgroundClub,
                Lineup? currentLineup = null)
                : base(id)
    {
        Name = name;
        ShieldUrl = shieldUrl;
        LeagueId = leagueId;
        Tier = tier;
        this.tShirtColor = tShirtColor;
        StadiumName = stadiumName;
        IsBackgroundClub = isBackgroundClub;
        CurrentLineup = currentLineup;
    }

    public static Club Create(
        string name,
        string shieldUrl,
        LeagueId leagueId,
        Tier tier,
        string tShirtColor,
        string stadiumName,
        bool isBackgroundClub,
        IClubSetupPolicy setupPolicy,
        Lineup? currentLineup = null,
        ClubId? clubId = null)
    {
        if (setupPolicy is null) throw new ArgumentNullException(nameof(setupPolicy));

        var id = clubId ?? new ClubId();
        var finances = setupPolicy.GetInitialFinances(tier);
        var goal = setupPolicy.GetSeasonGoal(tier);

        var newClub = new Club(
            id, name, shieldUrl, leagueId, tier, tShirtColor, stadiumName, isBackgroundClub, currentLineup
        );

        newClub.Finances = finances;
        newClub.SeasonGoal = goal;

        newClub.ValidateState();
        return newClub;
    }
    
    public static Club CreateForMatch(
        string name,
        string shieldUrl,
        LeagueId leagueId,
        Tier tier,
        string tShirtColor,
        string stadiumName,
        bool isBackgroundClub,
        Lineup? currentLineup,
        ClubId clubId,
        ClubFinances finances,
        string seasonGoal
    )
    {
        var club = new Club(
            clubId,
            name,
            shieldUrl,
            leagueId,
            tier,
            tShirtColor,
            stadiumName,
            isBackgroundClub,
            currentLineup
        );

        club.Finances = finances;
        club.SeasonGoal = seasonGoal;

        club.ValidateState();
        return club;
    }
    
    public void SetPlayerCount(int count)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count), "Player Count cannot be less than zero.");
        PlayerCount = count;
    }
    
    public void SetInitialFinances(ClubFinances finances)
    {
        Finances = finances ?? throw new ArgumentNullException(nameof(finances));
    }

    public void AssignLineup(Lineup lineup)
    {
        CurrentLineup =  lineup;
    }


    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Club name cannot be empty or have white space.", nameof(Name));
        if (string.IsNullOrWhiteSpace(ShieldUrl))
            throw new ArgumentException("Shield URL cannot be empty or have white space.", nameof(ShieldUrl));
        if (string.IsNullOrWhiteSpace(StadiumName))
            throw new ArgumentException("Stadium name cannot be empty or have white space.", nameof(StadiumName));
        if (string.IsNullOrWhiteSpace(tShirtColor))
            throw new ArgumentException("T-Shirt color cannot be empty or have white space.", nameof(tShirtColor));
        if (LeagueId == null)
            throw new ArgumentNullException(nameof(LeagueId), "LeagueId cannot be null.");
        if (!Enum.IsDefined(typeof(Tier), Tier))
            throw new ArgumentOutOfRangeException(nameof(Tier), "Invalid tier value."); ;
        
    }
}