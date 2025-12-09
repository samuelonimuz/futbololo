using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Club;

public sealed class ClubId(string? id = "") : UuidEntityId(id)
{
    public static ClubId create() => new ClubId(Guid.NewGuid().ToString());
}

public enum Tier
{
    SS = "Tier SS",
    S = "Tier S",
    A = "Tier A",
    B = "Tier B",
    C = "Tier C",
    D = "Tier D",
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
        clubId ??= new ClubId();
        Club newClub = new Club(clubId,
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
            throw new InvalidEntityStateException(this, nameof(Name), "Club name cannot be empty.");
        if (string.IsNullOrWhiteSpace(ShieldUrl))
            throw new InvalidEntityStateException(this, nameof(ShieldUrl), "Shield URL cannot be empty.");
        if (Players == null || Players.Count == 0)
            throw new InvalidEntityStateException(this, nameof(Players), "Club must have at least one player.");
        if (string.IsNullOrWhiteSpace(StadiumName))
            throw new InvalidEntityStateException(this, nameof(StadiumName), "Stadium name cannot be empty.");
        if (TrainingSessionsLeft < 0)
            throw new InvalidEntityStateException(this, nameof(TrainingSessionsLeft), "Training sessions left cannot be negative.");
        if (string.IsNullOrWhiteSpace(tShirtColor))
            throw new InvalidEntityStateException(this, nameof(tShirtColor), "T-Shirt color cannot be empty.");
        if (string.IsNullOrWhiteSpace(Catergory))
            throw new InvalidEntityStateException(this, nameof(Catergory), "Category cannot be empty.");
        if (managerId == null)
            throw new InvalidEntityStateException(this, nameof(ManagerId), "ManagerId cannot be null.");
        if (countryId == null)
            throw new InvalidEntityStateException(this, nameof(CountryId), "CountryId cannot be null.");
        if (leagueId == null)
            throw new InvalidEntityStateException(this, nameof(LeagueId), "LeagueId cannot be null.");
        if (!Enum.IsDefined(typeof(Tier), Tier))
            throw new InvalidEntityStateException(this, nameof(Tier), "Invalid tier value.");
        if (Players.Any(player => player == null))
            throw new InvalidEntityStateException(this, nameof(Players), "Players list cannot contain null values.");
        if (Players.GroupBy(p => p.Id).Any(g => g.Count() > 1))
            throw new InvalidEntityStateException(this, nameof(Players), "Players list contains duplicate player IDs.");
        
    }
}