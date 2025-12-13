using System;
using Domaincrafters.Domain;
using Hattrick.Domain.World;
using Hattrick.Domain.Club;
using Hattrick.Domain.Players;
namespace Hattrick.Domain.Matches;

public sealed class LineupProfileId(string? id = "") : UuidEntityId(id)
{
    public static LineupProfileId Create() => new LineupProfileId(Guid.NewGuid().ToString());
}

public class LineupProfile : Entity<LineupProfileId>
{
    public ClubId ClubId { get; private set; }
    public LineupName Formation { get; private set; }

    public int AttackingBase { get; private set; }
    public int PossessionBase { get; private set; }
    public int DefensiveBase { get; private set; }
    public int PressingBase { get; private set; }

    public int MasteryLevel { get; private set; }

    public int EffectiveAttacking   => AttackingBase   + MasteryLevel;
    public int EffectivePossession  => PossessionBase  + MasteryLevel;
    public int EffectiveDefensive   => DefensiveBase   + MasteryLevel;
    public int EffectivePressing    => PressingBase    + MasteryLevel;

    private LineupProfile(LineupProfileId id) : base(id) { }

    public LineupProfile(
        LineupProfileId id,
        ClubId clubId,
        LineupName formation,
        int attackingBase,
        int possessionBase,
        int defensiveBase,
        int pressingBase,
        int masteryLevel) : base(id)
    {
        ClubId = clubId;
        Formation = formation;
        AttackingBase = attackingBase;
        PossessionBase = possessionBase;
        DefensiveBase = defensiveBase;
        PressingBase = pressingBase;
        MasteryLevel = masteryLevel;
    }

    /// Create with default base stats for that formation & masteryLevel=1.
    public static LineupProfile CreateDefaultForClub(ClubId clubId, LineupName formation)
    {
        var (atk, poss, def, press) = GetDefaultBaseStats(formation);

        return new LineupProfile(
            LineupProfileId.Create(),
            clubId,
            formation,
            atk,
            poss,
            def,
            press,
            masteryLevel: 1);
    }

    private static (int Attacking, int Possession, int Defensive, int Pressing)
        GetDefaultBaseStats(LineupName formation)
        => formation switch
        {
            LineupName._4_3_3   => (70, 65, 60, 70),
            LineupName._4_2_3_1 => (68, 68, 65, 65),
            LineupName._4_4_2   => (65, 60, 65, 60),
            LineupName._4_1_4_1 => (62, 67, 70, 58),
            LineupName._4_3_1_2 => (72, 63, 60, 68),
            LineupName._3_5_2   => (66, 68, 70, 62),
            LineupName._3_4_3   => (74, 62, 58, 72),
            LineupName._5_3_2   => (58, 60, 76, 55),
            LineupName._4_5_1   => (60, 70, 68, 58),
            _ => throw new ArgumentOutOfRangeException(nameof(formation), formation, null)};

    public override void ValidateState()
    {
        if (ClubId is null)
            throw new ArgumentNullException(nameof(ClubId), "ClubId is required.");

        if (MasteryLevel is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(MasteryLevel), "MasteryLevel must be between 1 and 10.");
    }

    public void IncreaseMasteryLevel()
    {
        if (MasteryLevel >= 10) return;
        MasteryLevel++;
        // TODO mastery level up effects
    }
}