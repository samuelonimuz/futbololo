using Domaincrafters.Domain;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Domain.Authentication;

namespace Hattrick.Domain.Club;

public sealed class ClubId(string? id = "") : UuidEntityId(id)
{
    public static ClubId create() => new ClubId(Guid.NewGuid().ToString());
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
    public ManagerId ManagerId { get; private set; }
    public CountryId CountryId { get; private set; }
    public LeagueId LeagueId { get; private set; }
    public Tier Tier { get; private set; }
    public string Catergory { get; private set; }
    public string tShirtColor { get; private set; }
    public List<Player> Players { get; private set; }
    public string StadiumName { get; private set; }
    public bool IsBackgroundClub { get; private set; }
    public int TrainingSessionsLeft { get; private set; }

    public Club(ClubId id,
                string name,
                string shieldUrl,
                ManagerId managerId,
                CountryId countryId,
                LeagueId leagueId,
                Tier tier,
                string catergory,
                string tShirtColor,
                List<Player> players,
                string stadiumName,
                bool isBackgroundClub,
                int trainingSessionsLeft)
                : base(id)
    {
        Name = name;
        ShieldUrl = shieldUrl;
        ManagerId = managerId;
        CountryId = countryId;
        LeagueId = leagueId;
        Tier = tier;
        Catergory = catergory;
        this.tShirtColor = tShirtColor;
        Players = players;
        StadiumName = stadiumName;
        IsBackgroundClub = isBackgroundClub;
        TrainingSessionsLeft = trainingSessionsLeft;
    }

    public static Club Create(string name,
                              string shieldUrl,
                              ManagerId managerId,
                              CountryId countryId,
                              LeagueId leagueId,
                              Tier tier,
                              string catergory,
                              string tShirtColor,
                              List<Player> players,
                              string stadiumName,
                              bool isBackgroundClub,
                              int trainingSessionsLeft)
    {
        Club newClub = new Club(ClubId.create(),
                                    name,
                                    shieldUrl,
                                    managerId,
                                    countryId,
                                    leagueId,
                                    tier,
                                    catergory,
                                    tShirtColor,
                                    players,
                                    stadiumName,
                                    isBackgroundClub,
                                    trainingSessionsLeft);
        newClub.ValidateState();
        return newClub;
    }


    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Club name cannot be empty.", nameof(Name));
        if (string.IsNullOrWhiteSpace(ShieldUrl))
            throw new ArgumentException("Shield URL cannot be empty.", nameof(ShieldUrl));
        if (Players == null || Players.Count == 0)
            throw new ArgumentException("Club must have at least one player.", nameof(Players));
        if (string.IsNullOrWhiteSpace(StadiumName))
            throw new ArgumentException("Stadium name cannot be empty.", nameof(StadiumName));
        if (TrainingSessionsLeft < 0)
            throw new ArgumentOutOfRangeException(nameof(TrainingSessionsLeft), "Training sessions left cannot be negative.");
        if (string.IsNullOrWhiteSpace(tShirtColor))
            throw new ArgumentException("T-Shirt color cannot be empty.", nameof(tShirtColor));
        if (string.IsNullOrWhiteSpace(Catergory))
            throw new ArgumentException("Category cannot be empty.", nameof(Catergory));
        if (ManagerId == null)
            throw new ArgumentNullException(nameof(ManagerId), "ManagerId cannot be null.");
        if (CountryId == null)
            throw new ArgumentNullException(nameof(CountryId), "CountryId cannot be null.");
        if (LeagueId == null)
            throw new ArgumentNullException(nameof(LeagueId), "LeagueId cannot be null.");
        if (!Enum.IsDefined(typeof(Tier), Tier))
            throw new ArgumentOutOfRangeException(nameof(Tier), "Invalid tier value.");
        if (Players.Any(player => player == null))
            throw new ArgumentException("Players list cannot contain null values.", nameof(Players));
        if (Players.GroupBy(p => p.Id).Any(g => g.Count() > 1))
            throw new ArgumentException("Players list contains duplicate player IDs.", nameof(Players));
        
    }
}