using Domaincrafters.Domain;
using Hattrick.Domain.Matches;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Clubs;

public sealed class ClubId(string? id = "") : UuidEntityId(id)
{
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
    public CountryId CountryId { get; private set; }
    public LeagueId LeagueId { get; private set; }
    public Tier Tier { get; private set; }
    public string tShirtColor { get; private set; }
    public int PlayerCount { get; private set; }
    public string StadiumName { get; private set; }
    public bool IsBackgroundClub { get; private set; }
    public ClubStats ClubStats { get; private set; }
    public Lineup? CurrentLineup { get; private set; } = null;
    

    public Club(ClubId id,
                string name,
                string shieldUrl,
                CountryId countryId,
                LeagueId leagueId,
                Tier tier,
                string tShirtColor,
                string stadiumName,
                bool isBackgroundClub,
                ClubStats clubStats, 
                Lineup? currentLineup = null)
                : base(id)
    {
        Name = name;
        ShieldUrl = shieldUrl;
        CountryId = countryId;
        LeagueId = leagueId;
        Tier = tier;
        this.tShirtColor = tShirtColor;
        StadiumName = stadiumName;
        IsBackgroundClub = isBackgroundClub;
        ClubStats = clubStats;
        CurrentLineup = currentLineup;
    }

    public static Club Create(string name,
                              string shieldUrl,
                              CountryId countryId,
                              LeagueId leagueId,
                              Tier tier,
                              string tShirtColor,
                              string stadiumName,
                              bool isBackgroundClub,
                              ClubStats clubStats,
                              Lineup? currentLineup = null)
    {
        Club newClub = new Club(ClubId.Create(),
                                    name,
                                    shieldUrl,
                                    countryId,
                                    leagueId,
                                    tier,
                                    tShirtColor,
                                    stadiumName,
                                    isBackgroundClub,
                                    clubStats,
                                    currentLineup);
        
        newClub.ValidateState();
        return newClub;
    }
    
    public void SetPlayerCount(int count)
    {
        PlayerCount = count;
    }


    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Club name cannot be empty.", nameof(Name));
        if (string.IsNullOrWhiteSpace(ShieldUrl))
            throw new ArgumentException("Shield URL cannot be empty.", nameof(ShieldUrl));
        if (string.IsNullOrWhiteSpace(StadiumName))
            throw new ArgumentException("Stadium name cannot be empty.", nameof(StadiumName));
        if (string.IsNullOrWhiteSpace(tShirtColor))
            throw new ArgumentException("T-Shirt color cannot be empty.", nameof(tShirtColor));
        if (CountryId == null)
            throw new ArgumentNullException(nameof(CountryId), "CountryId cannot be null.");
        if (LeagueId == null)
            throw new ArgumentNullException(nameof(LeagueId), "LeagueId cannot be null.");
        if (!Enum.IsDefined(typeof(Tier), Tier))
            throw new ArgumentOutOfRangeException(nameof(Tier), "Invalid tier value."); ;
        
    }
}