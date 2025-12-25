using Domaincrafters.Domain;
using Hattrick.Domain.Clubs;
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
    public decimal MarketValue { get; private set; }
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
                  decimal marketValue,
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
        int overallRating,
        int contractDurationSeasons,
        DateOnly contractStart,
        DateOnly contractEnd,
        decimal marketValue,
        int shirtNumber,
        int trainingLevel = 1,
        bool isOnTransferList = false)
    {
        var playerId = PlayerId.Create();
        
        Random rng = new Random();
        
        int attacking = rng.Next(40, 99);      // 40-90
        int defending = rng.Next(40, 99);      // 40-90
        int passing = rng.Next(40, 99);        // 40-90
        int dribbling = rng.Next(40, 99);      // 40-90
        int pace = rng.Next(40, 99);           // 40-90
        int stamina = rng.Next(40, 99);        // 40-90
        int goalkeeping = rng.Next(40, 99);    // 40-90
        int mental = rng.Next(40, 99);

        // Stats aanmaken MET PlayerId
        PlayerStats stats = PlayerStats.Create(
            attacking: attacking,
            defending: defending,
            passing: passing,
            dribbling: dribbling,
            pace: pace,
            stamina: stamina,
            goalkeeping: goalkeeping,
            mental: mental
        );

        PlayerStatus status = PlayerStatus.CreateFresh(playerId);

        Player player = new Player(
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
        decimal marketValue,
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
    
    public void RenewContract(int additionalMonths)
    {
        if (ContractEnd is null)
            throw new InvalidOperationException("Contract end date is not set.");
        ContractEnd = ContractEnd.Value.AddMonths(additionalMonths);
        ContractDurationSeasons = (ContractEnd.Value.Year - ContractStart!.Value.Year) + 
                                  (ContractEnd.Value.Month > ContractStart.Value.Month ? 0 : -1);
    }
    public decimal CalculateContractRenewalCost(int additionalMonths)
    {
        decimal baseWage = MarketValue * 0.02m / 12;
        decimal ratingMultiplier = 1 + (OverallRating / 100m); // higher rating increases cost
        // decimal trainingMultiplier = 1 + (TrainingLevel / 10m); // higher training level increases cost
        decimal monthlyWage = baseWage * ratingMultiplier;
        return monthlyWage * additionalMonths;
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