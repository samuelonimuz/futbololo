using System.Collections.Generic;
using System.Threading.Tasks;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.MatchEngine;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;
using Hattrick.Domain.Players;
using Moq;
using Xunit;

namespace Hattrick.UnitTests.Application.MatchEngine;

public class MatchSimulationServiceTests
{
    private static Club CreateClub(string name = "TestClub")
    {
        // Create 11 players for a valid lineup
        var players = new List<LineupPlayer>();
        for (int i = 0; i < 11; i++)
        {
            players.Add(LineupPlayer.Create(
                $"Player{i+1}",
                (PlayerPosition)(i % 11),
                i + 1,
                PlayerStats.Create(50, 50, 50, 50, 50, 50, 50, 50)
            ));
        }
        var lineup = Lineup.Create(name, "logo.png", players);
        return new Club(
            ClubId.Create(),
            name,
            "shield.png",
            LeagueId.Create(),
            Tier.A,
            "Red",
            "Stadium",
            false,
            lineup
        );
    }

    [Fact]
    public async Task SimulateMatchAsync_RealTimeFalse_ReturnsResultWithEvents()
    {
        var publisherMock = new Mock<IMatchEventPublisher>();
        var service = new MatchSimulationService(publisherMock.Object);
        var matchId = MatchId.Create();
        var clubHome = CreateClub("Home");
        var clubAway = CreateClub("Away");

        var result = await service.SimulateMatchAsync(matchId, clubHome, clubAway, realTime: false);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Events);
        publisherMock.Verify(x => x.PublishEventAsync(It.IsAny<MatchEvent>()), Times.Never);
    }

    [Fact]
    public async Task SimulateMatchAsync_RealTimeTrue_PublishesEvents()
    {
        var publisherMock = new Mock<IMatchEventPublisher>();
        publisherMock.Setup(x => x.PublishEventAsync(It.IsAny<MatchEvent>())).Returns(Task.CompletedTask);
        var service = new MatchSimulationService(publisherMock.Object);
        var matchId = MatchId.Create();
        var clubHome = CreateClub("Home");
        var clubAway = CreateClub("Away");

        var result = await service.SimulateMatchAsync(matchId, clubHome, clubAway, realTime: true);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Events);
        publisherMock.Verify(x => x.PublishEventAsync(It.IsAny<MatchEvent>()), Times.AtLeastOnce);
    }
}