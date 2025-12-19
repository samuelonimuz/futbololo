namespace Hattrick.Domain.Clubs;

public interface IClubSetupPolicy
{
    string GetSeasonGoal(Tier tier);
    ClubFinances GetInitialFinances(Tier tier);
}