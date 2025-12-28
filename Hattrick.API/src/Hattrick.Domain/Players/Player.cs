using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Players;

public sealed class PlayerId(string? id = "") : UuidEntityId(id)
{
    private PlayerId() : this(default!)
    {
    }

    public static PlayerId Create(string id = "") => new PlayerId(id);
}

public enum PreferredFoot
{
    Right,
    Left,
    Both
}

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

public class Player : Entity<PlayerId> // TODO create PlayerInformation
{
    public const int MaxTrainingLevel = 10;
    public string FullName { get; private set; } = default!;
    public string FaceUrl { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public int TrainingLevel { get; private set; }
    public Country Nationality { get; private set; }
    public int? HeightCm { get; private set; }
    public int? WeightKg { get; private set; }
    public PreferredFoot PreferredFoot { get; private set; }
    public PlayerPosition NaturalPosition { get; private set; }
    public PlayerPosition? SecondaryPosition { get; private set; }
    public ClubId CurrentClubId { get; private set; }
    public int OverallRating { get; private set; } // TODO make calculated property from stats
    public int? ContractDurationSeasons { get; private set; }
    public bool IsOnTransferList { get; private set; }
    public Money MarketValue { get; private set; } = Money.Zero();
    public int ShirtNumber { get; private set; }
    public DateOnly? ContractStart { get; private set; }
    public DateOnly? ContractEnd { get; private set; }
    public List<string> Titles { get; private set; } // TODO: make value object maybe
    public PlayerStats Stats { get; private set; } = default!;
    public PlayerStatus Status { get; private set; } = default!;

    public Player() : base(new PlayerId("")) 
    {
    }
    
    public Player(PlayerId id,
                  string fullName,
                  string faceUrl,
                  DateOnly dateOfBirth,
                  int trainingLevel,
                  Country nationality,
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
                  Money marketValue,
                  int shirtNumber,
                  List<string> titles,
                  PlayerStats stats,
                  PlayerStatus status): base(id)
    {
        FullName = fullName;
        FaceUrl = faceUrl;
        DateOfBirth = dateOfBirth;
        TrainingLevel = trainingLevel;
        Nationality = nationality;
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
        Stats = stats;
        Status = status;
    }

    public static Player Create(
        string fullName,
        string faceUrl,
        DateOnly dateOfBirth,
        Country nationality,
        int? heightCm,
        int? weightKg,
        PreferredFoot preferredFoot,
        PlayerPosition naturalPosition,
        PlayerPosition? secondaryPosition,
        ClubId currentClubId,
        Tier clubTier,
        int contractDurationSeasons,
        DateOnly contractStart,
        DateOnly contractEnd,
        int shirtNumber,
        IPlayerValuationPolicy valuationPolicy,
        int trainingLevel = 1,
        bool isOnTransferList = false,
        PlayerId? forcedId = null,
        PlayerStats? forcedStats = null)
    {
        if (valuationPolicy is null) throw new ArgumentNullException(nameof(valuationPolicy));

        var playerId = forcedId ?? PlayerId.Create();
        var rng = new Random();

        var stats = forcedStats ?? PlayerStats.Create(
            attacking: rng.Next(40, 99),
            defending: rng.Next(40, 99),
            passing: rng.Next(40, 99),
            dribbling: rng.Next(40, 99),
            pace: rng.Next(40, 99),
            stamina: rng.Next(40, 99),
            goalkeeping: rng.Next(40, 99),
            mental: rng.Next(40, 99)
        );

        int overall = CalculateOverall(stats);
        int age = CalculateAge(dateOfBirth, DateOnly.FromDateTime(DateTime.UtcNow));
        Money marketValue = valuationPolicy.CalculateMarketValue(naturalPosition, age, stats, clubTier);

        var status = PlayerStatus.CreateFresh(playerId);

        var player = new Player(
            id: playerId,
            fullName: fullName,
            faceUrl: faceUrl,
            dateOfBirth: dateOfBirth,
            trainingLevel: trainingLevel,
            nationality: nationality,
            heightCm: heightCm,
            weightKg: weightKg,
            preferredFoot: preferredFoot,
            naturalPosition: naturalPosition,
            secondaryPosition: secondaryPosition,
            currentClubId: currentClubId,
            overallRating: overall,
            contractDurationSeasons: contractDurationSeasons,
            contractStart: contractStart,
            contractEnd: contractEnd,
            isOnTransferList: isOnTransferList,
            marketValue: marketValue,
            shirtNumber: shirtNumber,
            titles: new List<string>(),
            stats: stats,
            status: status
        );

        player.ValidateState();
        return player;
    }

    
    public static Player CreateWithStats(
        PlayerId playerId,
        string fullName,
        string faceUrl,
        DateOnly dateOfBirth,
        Country nationality,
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
        Money marketValue,
        int shirtNumber,
        PlayerStats stats,  // Stats als parameter!
        int trainingLevel = 1,
        bool isOnTransferList = false)
    {
        PlayerStatus status = PlayerStatus.CreateFresh(playerId);
        
        var player = new Player(
            id: playerId,
            fullName: fullName,
            faceUrl: faceUrl,
            dateOfBirth: dateOfBirth,
            trainingLevel: trainingLevel,
            nationality: nationality,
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
            titles: new List<string>(),  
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

    public void UpdateMarketValue(Money newValue)
    {
        if (newValue.Amount < 0) throw new ArgumentOutOfRangeException(nameof(newValue));
        MarketValue = newValue;
    }

    
    
    private static int CalculateAge(DateOnly dob, DateOnly today)
    {
        int age = today.Year - dob.Year;
        if (today.Month < dob.Month || (today.Month == dob.Month && today.Day < dob.Day))
            age--;
        return age;
    }
    
    private static int CalculateOverall(PlayerStats s)
        => (int)Math.Round(
            (s.Attacking + s.Defending + s.Passing + s.Dribbling + s.Pace + s.Stamina + s.Goalkeeping + s.Mental) / 8m
        );
    
    public void AssignStats(PlayerStats stats)
    {
        Stats = stats;
        // PlayerStatsId = stats.Id;
    }
    
    
    public bool HasActiveContract(DateOnly todayUtc)
        => ContractStart is not null
           && ContractEnd is not null
           && ContractStart.Value <= todayUtc
           && ContractEnd.Value >= todayUtc;

    public void PutOnTransferList() => IsOnTransferList = true;
    
    public void RemoveFromTransferList() => IsOnTransferList = false;

    public void TransferTo(ClubId newClubId, DateOnly newContractStart, DateOnly newContractEnd, int newShirtNumber)
    {
        CurrentClubId = newClubId;
        ContractStart = newContractStart;
        ContractEnd = newContractEnd;
        ShirtNumber = newShirtNumber;
        IsOnTransferList = false;
    }
    
    public void RenewContract(int additionalMonths)
    {
        if (ContractEnd is null)
            throw new InvalidOperationException("Contract end date is not set.");
        ContractEnd = ContractEnd.Value.AddMonths(additionalMonths);
        ContractDurationSeasons = (ContractEnd.Value.Year - ContractStart!.Value.Year) + 
                                  (ContractEnd.Value.Month > ContractStart.Value.Month ? 0 : -1);
    }
    
    
    public Money CalculateContractRenewalCost(int additionalMonths)
    {
        var baseMonthly =
            MarketValue.Amount * 0.02m / 12m;

        var ratingMultiplier = 1m + (OverallRating / 100m);

        var total =
            baseMonthly * ratingMultiplier * additionalMonths;

        return new Money(decimal.Round(total, 2), MarketValue.Currency);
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
        
        if (Nationality == null) throw new ArgumentNullException(nameof(Nationality), "Nationality cannot be null.");
    }
}