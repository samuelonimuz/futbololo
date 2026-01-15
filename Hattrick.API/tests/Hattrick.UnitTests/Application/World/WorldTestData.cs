using Hattrick.Application.Contracts.Data;
using Hattrick.UnitTests.Application.TransferTests;

namespace Hattrick.UnitTests.Application.World;

public class WorldTestData : TransferTestData
{
    public LeagueData CreateLeagueData(
        string leagueId,
        string name = "Premier League",
        string shortName = "EPL",
        string countryName = "England",
        string countryCode = "ENG",
        string flagUrl = "https://example.com/flag.png",
        string difficultyLevel = "Hard",
        string type = "League",
        int maxTeams = 20,
        int promotionSlots = 3,
        int relegationSlots = 3
    )
    {
        return new LeagueData(
            Id: leagueId,
            Name: name,
            ShortName: shortName,
            CountryName: countryName,
            CountryCode: countryCode,
            FlagUrl: flagUrl,
            DifficultyLevel: difficultyLevel,
            Type: type,
            MaxTeams: maxTeams,
            PromotionSlots: promotionSlots,
            RelegationSlots: relegationSlots
        );
    }
}
