using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Players;

public sealed class PlayerId(string? id = "") : UuidEntityId(id)
{
    public static PlayerId create() => new PlayerId(Guid.NewGuid().ToString());
}

public enum PreferredFoot
{
    Right,
    Left,
    Both
}

// TODO expand as needed for training feature
public enum TrainingFocus
{
    None,
    Attacking,
    Defending,
    Passing,
    Dribbling,
    Pace,
    Stamina,
    Goalkeeping,
    Mental,
    Recovery
}

public class Player : Entity<PlayerId>
{
    //Training level for later
    public const int MaxTrainingLevel = 10;

    public string FullName { get; private set; } = default!;
    public string FaceUrl { get; private set; } = default!;

    public DateOnly DateOfBirth { get; private set; } // age 

    /// 1..10 progression purchased via training system :contentReference[oaicite:4]{index=4}
    public int TrainingLevel { get; private set; }
    public CountryId NationalityId { get; private set; }
    public Country? Nationality { get; private set; }
    public int? HeightCm { get; private set; }
    public int? WeightKg { get; private set; }
    public PreferredFoot PreferredFoot { get; private set; }
    public PlayerPosition NaturalPosition { get; private set; }
    // TODO for position in lineup later
    public PlayerPosition? SecondaryPosition { get; private set; }
    public ClubId CurrentClubId { get; private set; }
    public int OverallRating { get; private set; }
    public int ContractDurationSeasons { get; private set; } // 1 season or 2 seasons 
    public bool IsOnTransferList { get; private set; }
    public decimal MarketValue { get; private set; }
    public int ShirtNumber { get; private set; }
    public DateOnly ContractStart { get; private set; }
    public DateOnly ContractEnd { get; private set; }
    // Navigation objects (1–1)
    public int Titles { get; private set; }
    // public PlayerStatsId PlayerStatsId { get; private set; } 
    public PlayerStats Stats { get; private set; } = default!;
    public PlayerStatus Status { get; private set; } = default!;

    // 1–many seasons
    private readonly List<PlayerSeasonStats> _seasonStats = new();
    public IReadOnlyCollection<PlayerSeasonStats> SeasonStats => _seasonStats.AsReadOnly();

    public Player() : base(new PlayerId("")) 
    {
    }
    
    public Player(PlayerId id,
                  string fullName,
                  string faceUrl,
                  DateOnly dateOfBirth,
                  int trainingLevel,
                  CountryId nationalityId,
                  int? heightCm,
                  int? weightKg,
                  PreferredFoot preferredFoot,
                  PlayerPosition naturalPosition,
                  PlayerPosition? secondaryPosition,
                  ClubId currentClubId,
                  int overallRating,
                  int contractDurationSeasons,
                  DateOnly contractStart,
                  DateOnly contractEnd,
                  bool isOnTransferList,
                  decimal marketValue,
                  int shirtNumber,
                  int titles,
                  // PlayerStatsId statsId,
                  PlayerStats stats,
                  PlayerStatus status): base(id)
    {
        FullName = fullName;
        FaceUrl = faceUrl;
        DateOfBirth = dateOfBirth;
        TrainingLevel = trainingLevel;
        NationalityId = nationalityId;
        HeightCm = heightCm;
        WeightKg = weightKg;
        PreferredFoot = preferredFoot;
        NaturalPosition = naturalPosition;
        SecondaryPosition = secondaryPosition;
        CurrentClubId = currentClubId;
        OverallRating = overallRating;
        ContractDurationSeasons = contractDurationSeasons;
        ContractStart = contractStart;
        ContractEnd = contractEnd;
        IsOnTransferList = isOnTransferList;
        MarketValue = marketValue;
        ShirtNumber = shirtNumber;
        Titles = titles;
        // PlayerStatsId = statsId;
        Stats = stats;
        Status = status;
    }

    public static Player Create(
        string fullName,
        string faceUrl,
        DateOnly dateOfBirth,
        CountryId nationalityId,
        int? heightCm,
        int? weightKg,
        PreferredFoot preferredFoot,
        PlayerPosition naturalPosition,
        PlayerPosition? secondaryPosition,
        ClubId currentClubId,
        int overallRating,
        int contractDurationSeasons,
        DateOnly contractStart,
        DateOnly contractEnd,
        decimal marketValue,
        int shirtNumber,
        int trainingLevel = 1,
        bool isOnTransferList = false,
        int titles = 0
        )
    {
        var playerId = PlayerId.create();

        var stats = PlayerStats.Create(
            attacking: 0,
            defending: 0,
            passing: 0,
            dribbling: 0,
            pace: 0,
            stamina: 0,
            goalkeeping: 0,
            mental: 0
        );

        var status = PlayerStatus.CreateFresh(playerId);

        var player = new Player(
            id: playerId,
            fullName: fullName,
            faceUrl: faceUrl,
            dateOfBirth: dateOfBirth,
            trainingLevel: trainingLevel,
            nationalityId: nationalityId,
            heightCm: heightCm,
            weightKg: weightKg,
            preferredFoot: preferredFoot,
            naturalPosition: naturalPosition,
            secondaryPosition: secondaryPosition,
            currentClubId: currentClubId,
            overallRating: overallRating,
            contractDurationSeasons: contractDurationSeasons,
            contractStart: contractStart,
            contractEnd: contractEnd,
            isOnTransferList: isOnTransferList,
            marketValue: marketValue,
            shirtNumber: shirtNumber,
            titles: titles,
            // statsId: stats.Id,    
            stats: stats,
            status: status
        );
        player.ValidateState();
        return player;
    }

    public bool CanIncreaseTrainingLevel() => TrainingLevel < MaxTrainingLevel;

    public void IncreaseTrainingLevel()
    {
        if (!CanIncreaseTrainingLevel())
            throw new InvalidOperationException("Player has reached max training level.");

        TrainingLevel++;
    }

    public void UpdateMarketValue(decimal newValue)
    {
        if (newValue < 0)
            throw new ArgumentOutOfRangeException(nameof(newValue), "Market value cannot be negative.");

        MarketValue = newValue;
    }
    
    public void AssignStats(PlayerStats stats)
    {
        Stats = stats;
        // PlayerStatsId = stats.Id;
    }

    public void PutOnTransferList() => IsOnTransferList = true;
    public void RemoveFromTransferList() => IsOnTransferList = false;

    public void ChangeClub(ClubId newClubId, DateOnly newContractStart, DateOnly newContractEnd, int newShirtNumber)
    {
        CurrentClubId = newClubId;
        ContractStart = newContractStart;
        ContractEnd = newContractEnd;
        ShirtNumber = newShirtNumber;
    }

    public void AddSeasonStats(PlayerSeasonStats stats)
    {
        _seasonStats.Add(stats);
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(FullName))
            throw new ArgumentException("Full name cannot be empty.", nameof(FullName));

        if (CurrentClubId is null)
            throw new ArgumentNullException(nameof(CurrentClubId), "Current club is required.");

        if (TrainingLevel is < 1 or > MaxTrainingLevel)
            throw new ArgumentOutOfRangeException(nameof(TrainingLevel), $"Training level must be 1–{MaxTrainingLevel}.");

        if (OverallRating is < 0 or > 99)
            throw new ArgumentOutOfRangeException(nameof(OverallRating), "Overall rating must be between 0 and 99.");

        if (ContractEnd < ContractStart)
            throw new ArgumentException("Contract end must be after contract start.", nameof(ContractEnd));

        if (ShirtNumber is < 1 or > 99)
            throw new ArgumentOutOfRangeException(nameof(ShirtNumber), "ShirtNumber must be 1–99.");
        
    }



}