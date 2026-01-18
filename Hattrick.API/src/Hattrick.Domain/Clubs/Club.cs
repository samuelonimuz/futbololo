using System.Diagnostics.CodeAnalysis;
using Domaincrafters.Domain;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Matches;

namespace Hattrick.Domain.Clubs;

public sealed class ClubId(string? id = "") : UuidEntityId(id)
{
    [ExcludeFromCodeCoverage]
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

    // Not used yet, but reserved for future use (if club relagates to lower league, it can become a background club, unplayable)
    public bool IsBackgroundClub { get; private set; }
    
    // Used when club is involved in a match, clubs changes lineup for each match
    public Lineup? CurrentLineup { get; private set; } = null;
    
    public ClubFinances Finances { get; private set; } = ClubFinances.Create(0m, 0m, 0m);
    public string SeasonGoal { get; private set; } = string.Empty;
    
    private readonly List<FinanceTransaction> _transactions = new();
    public IReadOnlyList<FinanceTransaction> Transactions => _transactions;

    [ExcludeFromCodeCoverage]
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

        var id = clubId ?? ClubId.Create();
        var finances = setupPolicy.GetInitialFinances(tier);
        var goal = setupPolicy.GetSeasonGoal(tier);

        var club = new Club(
            id, name, shieldUrl, leagueId, tier, tShirtColor, stadiumName, isBackgroundClub, currentLineup);

        club.Finances = finances;
        club.SeasonGoal = goal;
        
        // Record the initial balance transaction to keep financial history consistent
        club.RecordTransaction(new FinanceTransaction(
            DateTime.UtcNow,
            FinanceCategory.InitialBalance,
            finances.Balance,
            "Initial club balance"));

        club.ValidateState();
        return club;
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
        ClubFinances finances,  // Needed for later to implement match rewards, add money for winning matches, etc.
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
    
    // Needed for adding money from match rewards, sponsorships in the future (not used yet)
    public void ReceiveIncome(DateTime occurredAtUtc, FinanceCategory category, Money amount, string description, string? referenceId = null)
    {
        if (amount.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));

        Finances.AddBalance(amount);
        RecordTransaction(new FinanceTransaction(occurredAtUtc, category, amount, description, referenceId));
    }
    
    // Needed for paying various club expenses in the future (not used yet)
    public FinanceTransaction SpendWage(DateTime occurredAtUtc, Money amount, string description, string? referenceId = null)
    {
        Finances.SpendWage(amount);
        return RecordTransaction(new FinanceTransaction(
            occurredAtUtc,
            FinanceCategory.ContractRenewal,
            new Money(-amount.Amount),
            description,
            referenceId
        ));
    }
    
    public FinanceTransaction SpendTransfer(DateTime occurredAtUtc, Money fee, string description, string? referenceId = null)
    {
        if (fee.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(fee));

        Finances.SpendTransfer(fee);
        return RecordTransaction(new FinanceTransaction(
            occurredAtUtc,
            FinanceCategory.PlayerPurchase,
            new Money(-fee.Amount),
            description,
            referenceId
        ));
    }
    
    public FinanceTransaction ReceiveTransferIncome(DateTime occurredAtUtc, Money fee, string description, string? referenceId = null)
    {
        if (fee.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(fee));

        Finances.ReceiveTransfer(fee);
        return RecordTransaction(new FinanceTransaction(
            occurredAtUtc,
            FinanceCategory.PlayerSale,
            fee,
            description,
            referenceId
        ));
    }

    // Record the initial balance transaction to keep financial history consistent
    private FinanceTransaction RecordTransaction(FinanceTransaction tx)
    {
        _transactions.Add(tx);
        return tx;
    }

    public void AssignLineup(Lineup lineup)
    {
        CurrentLineup =  lineup;
    }
    
    public void OnPlayerBought()
    {
        PlayerCount++;
    }

    public void OnPlayerSold()
    {
        if (PlayerCount <= 0)
            throw new InvalidOperationException("PlayerCount cannot go below 0.");

        PlayerCount--;
    }


    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Club name cannot be empty or have white space.");
        if (string.IsNullOrWhiteSpace(ShieldUrl))
            throw new ArgumentException("Shield URL cannot be empty or have white space.");
        if (string.IsNullOrWhiteSpace(StadiumName))
            throw new ArgumentException("Stadium name cannot be empty or have white space.");
        if (string.IsNullOrWhiteSpace(tShirtColor))
            throw new ArgumentException("T-Shirt color cannot be empty or have white space.");
        if (LeagueId == null)
            throw new ArgumentNullException("LeagueId cannot be null.");
        if (!Enum.IsDefined(typeof(Tier), Tier))
            throw new ArgumentOutOfRangeException("Invalid tier value.");
        
    }
}