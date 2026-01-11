using System.Runtime.Serialization;
using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.Extensions.Logging;
using Moq;
using Match = System.Text.RegularExpressions.Match;

namespace Hattrick.UnitTests.Application.MatchEngine;

public class StartMatchTests
{
    private readonly Mock<IMatchRepository> _matchRepository = new();
    private readonly Mock<ISeasonRepository> _seasonRepository = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<IFindClubWithPlayersByIdQuery> _query = new();
    private readonly Mock<IMatchSimulationService> _matchSimulationService = new();
    private readonly Mock<ILogger<StartMatch>> _logger = new();

    private StartMatch CreateSut()
        => new StartMatch(
            _matchRepository.Object,
            _seasonRepository.Object,
            _uow.Object,
            _query.Object,
            _matchSimulationService.Object,
            _logger.Object);

    [Fact]
    public async Task Execute_WhenLiveMatchNotFound_Throws()
    {
        var sut = CreateSut();

        var input = new StartMatchInput(
            ClubIdA: "clubA",
            ClubIdB: "clubB",
            LineupHome: null,
            LineupAway: null,
            MatchId: "match-1",
            RealTime: true
        );

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional<Match>.Empty);

        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(input));
    }

    [Fact]
    public async Task Execute_WhenLiveMatchAlreadyPlayed_Throws()
    {
        var sut = CreateSut();

        var input = new StartMatchInput("clubA", "clubB", null, null, "match-1", true);

        var playedMatch = CreateMatch(matchId: "match-1", homeClubId: "clubA", awayClubId: "clubB", round: 1, isPlayed: true);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(playedMatch));

        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(input));
    }

    [Fact]
    public async Task Execute_HappyPath_SimulatesLiveAndOtherMatches_UpdatesStandings_SavesAndCommits()
    {
        var sut = CreateSut();

        var input = new StartMatchInput("clubA", "clubB", CreateLineup("Home"), CreateLineup("Away"), "match-live", true);

        var liveMatch = CreateMatch(matchId: "match-live", homeClubId: "clubA", awayClubId: "clubB", round: 7, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.Is<MatchId>(m => m.Value == "match-live")))
            .ReturnsAsync(Optional.Of(liveMatch));

        // Fetch clubs used for the live match mapping
        _query.Setup(q => q.Fetch("clubA")).ReturnsAsync(CreateClubData("clubA", "League-1"));
        _query.Setup(q => q.Fetch("clubB")).ReturnsAsync(CreateClubData("clubB", "League-1"));

        // Live simulation result (must include Events with first event containing MatchId, and last event with Data home/awayScore)
        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Domain.Clubs.Club>(), It.IsAny<Domain.Clubs.Club>()))
            .ReturnsAsync(CreateResult(matchId: "match-live", homeScore: 2, awayScore: 1));

        // After live match, code asks for other matches in same round excluding live match
        var otherMatch1 = CreateMatch(matchId: "m2", homeClubId: "clubC", awayClubId: "clubD", round: 7, isPlayed: false);
        var otherMatch2 = CreateMatch(matchId: "m3", homeClubId: "clubE", awayClubId: "clubF", round: 7, isPlayed: false);

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(7, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(new List<Match> { otherMatch1, otherMatch2 }));

        // Fetch clubs for other matches
        _query.Setup(q => q.Fetch("clubC")).ReturnsAsync(CreateClubData("clubC", "League-1"));
        _query.Setup(q => q.Fetch("clubD")).ReturnsAsync(CreateClubData("clubD", "League-1"));
        _query.Setup(q => q.Fetch("clubE")).ReturnsAsync(CreateClubData("clubE", "League-2"));
        _query.Setup(q => q.Fetch("clubF")).ReturnsAsync(CreateClubData("clubF", "League-2"));

        // Other match simulations (realTime = false)
        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.Is<MatchId>(m => m.Value == "m2"), It.IsAny<Domain.Clubs.Club>(), It.IsAny<Domain.Clubs.Club>(), false))
            .ReturnsAsync(CreateResult(matchId: "m2", homeScore: 0, awayScore: 0));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.Is<MatchId>(m => m.Value == "m3"), It.IsAny<Domain.Clubs.Club>(), It.IsAny<Domain.Clubs.Club>(), false))
            .ReturnsAsync(CreateResult(matchId: "m3", homeScore: 1, awayScore: 3));

        // Grouping by league loads season by leagueId and updates it
        var seasonLeague1 = new Mock<SeasonData>(MockBehavior.Loose); // if SeasonData is a class; adjust if different
        var seasonLeague2 = new Mock<SeasonData>(MockBehavior.Loose);

        // NOTE: If your season aggregate is not SeasonData, replace types accordingly.
        // The use case calls: seasonDetails.Value.RegisterClubs(...) and .ProcessLegResults(...), then seasonRepository.Update(seasonDetails.Value)
        // We cannot easily mock those methods unless the type is virtual/interface. If they are concrete non-virtual, use real Season object or just verify Update called.

        _seasonRepository
            .Setup(r => r.ByLeagueId(It.Is<LeagueId>(l => l.Value == "League-1")))
            .ReturnsAsync(Optional.Of(seasonLeague1.Object));

        _seasonRepository
            .Setup(r => r.ByLeagueId(It.Is<LeagueId>(l => l.Value == "League-2")))
            .ReturnsAsync(Optional.Of(seasonLeague2.Object));

        // Save calls
        _matchRepository.Setup(r => r.Save(It.IsAny<Match>())).Returns(Task.CompletedTask);
        _seasonRepository.Setup(r => r.Update(It.IsAny<SeasonData>())).Returns(Task.CompletedTask);

        _uow.Setup(u => u.Do()).Returns(Task.CompletedTask);

        var result = await sut.Execute(input);

        Assert.Equal(7, result.RoundNumber);

        // Live match simulated once (overload without explicit realTime bool)
        _matchSimulationService.Verify(
            s => s.SimulateMatchAsync(It.Is<MatchId>(m => m.Value == "match-live"),
                It.IsAny<Club>(),
                It.IsAny<Club>()),
            Times.Once);

        // Other matches simulated with realTime = false
        _matchSimulationService.Verify(
            s => s.SimulateMatchAsync(It.Is<MatchId>(m => m.Value == "m2"),
                It.IsAny<Club>(),
                It.IsAny<Club>(),
                false),
            Times.Once);

        _matchSimulationService.Verify(
            s => s.SimulateMatchAsync(It.Is<MatchId>(m => m.Value == "m3"),
                It.IsAny<Club>(),
                It.IsAny<Club>(),
                false),
            Times.Once);

        // Matches saved: live + 2 others
        _matchRepository.Verify(r => r.Save(It.IsAny<Match>()), Times.Exactly(3));

        // Seasons updated (two leagues)
        _seasonRepository.Verify(r => r.Update(It.IsAny<SeasonData>()), Times.Exactly(2));

        // Unit of work committed once
        _uow.Verify(u => u.Do(), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenNoOtherMatchesForRound_Throws()
    {
        var sut = CreateSut();

        var input = new StartMatchInput("clubA", "clubB", CreateLineup("Home"), CreateLineup("Away"), "match-live", true);

        var liveMatch = CreateMatch(matchId: "match-live", homeClubId: "clubA", awayClubId: "clubB", round: 3, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(liveMatch));

        _query.Setup(q => q.Fetch("clubA")).ReturnsAsync(CreateClubData("clubA", "League-1"));
        _query.Setup(q => q.Fetch("clubB")).ReturnsAsync(CreateClubData("clubB", "League-1"));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Domain.Clubs.Club>(), It.IsAny<Domain.Clubs.Club>()))
            .ReturnsAsync(CreateResult(matchId: "match-live", homeScore: 2, awayScore: 1));

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(3, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional<List<Match>>.Empty);

        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(input));
    }

    [Fact]
    public async Task Execute_WhenAnOtherMatchIsAlreadyPlayed_Throws()
    {
        var sut = CreateSut();

        var input = new StartMatchInput("clubA", "clubB", CreateLineup("Home"), CreateLineup("Away"), "match-live", true);

        var liveMatch = CreateMatch(matchId: "match-live", homeClubId: "clubA", awayClubId: "clubB", round: 5, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(liveMatch));

        _query.Setup(q => q.Fetch("clubA")).ReturnsAsync(CreateClubData("clubA", "League-1"));
        _query.Setup(q => q.Fetch("clubB")).ReturnsAsync(CreateClubData("clubB", "League-1"));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Domain.Clubs.Club>(), It.IsAny<Domain.Clubs.Club>()))
            .ReturnsAsync(CreateResult(matchId: "match-live", homeScore: 2, awayScore: 1));

        var alreadyPlayedOther = CreateMatch(matchId: "m2", homeClubId: "clubC", awayClubId: "clubD", round: 5, isPlayed: true);

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(5, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(new List<Match> { alreadyPlayedOther }));

        await Assert.ThrowsAsync<ArgumentException>(() => sut.Execute(input));
    }

    // ------------------------
    // Test helpers (adjust if your domain types differ)
    // ------------------------

    private static Lineup CreateLineup(string clubName)
    {
        var players = new List<LineupPlayer>();

        for (int i = 0; i < 11; i++)
        {
            players.Add(LineupPlayer.Create(
                fullName: $"{clubName}-P{i}",
                naturalPosition: PlayerPosition.CM,
                shirtNumber: i + 1,
                stats: PlayerStats.Create(
                    attacking: 50,
                    defending: 50,
                    passing: 50,
                    dribbling: 50,
                    pace: 50,
                    stamina: 50,
                    goalkeeping: 10,
                    mental: 50
                )
            ));
        }

        return Lineup.Create(clubName, "shield.png", players);
    }

    private static ClubData CreateClubData(string id, string leagueId)
    {
        return new ClubData
        {
            Id = id,
            Name = $"Club-{id}",
            ShieldUrl = "shield.png",
            LeagueId = leagueId,
            Tier = 1,
            tShirtColor = "Red",
            StadiumName = "Stadium",
            IsBackgroundClub = false,
            Balance = 1000,
            TransferBudget = 500,
            WageBudget = 500,
            SeasonGoal = "Midtable",
            Players = CreatePlayers()
        };
    }

    private static List<PlayerData> CreatePlayers()
    {
        var list = new List<PlayerData>();
        for (int i = 0; i < 11; i++)
        {
            list.Add(new PlayerData
            {
                Information = new PlayerInformationData
                {
                    FullName = $"Player {i}",
                    NaturalPosition = PlayerPosition.CM
                },
                ShirtNumber = i + 1,
                Stats = new PlayerStatsData
                {
                    Attacking = 50,
                    Defending = 50,
                    Passing = 50,
                    Dribbling = 50,
                    Pace = 50,
                    Stamina = 50,
                    Goalkeeping = 10,
                    Mental = 50
                }
            });
        }
        return list;
    }

    private static MatchResultResponse CreateResult(string matchId, int homeScore, int awayScore)
    {
        // StartMatch reads:
        // - ownMatchId = ownMatchResult.Events.First().MatchId
        // - endData = result.Events.Last()
        // - endData.Data["homeScore"], ["awayScore"]
        var start = new MatchEventDto
        {
            MatchId = matchId,
            Minute = 0,
            Type = "Start",
            Data = new Dictionary<string, object>()
        };

        var end = new MatchEventDto
        {
            MatchId = matchId,
            Minute = 89,
            Type = "End",
            Data = new Dictionary<string, object>
            {
                ["homeScore"] = homeScore,
                ["awayScore"] = awayScore
            }
        };

        return new MatchResultResponse
        {
            Events = new List<MatchEventDto> { start, end },
            RoundNumber = 0
        };
    }

    private static Match CreateMatch(string matchId, string homeClubId, string awayClubId, int round, bool isPlayed)
    {
        // Try to use a domain factory or constructor if available
        // Otherwise, use reflection as fallback and set all required properties
        var matchType = typeof(Match);
        Match m;
        var ctor = matchType.GetConstructor(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance, null, System.Type.EmptyTypes, null);
        if (ctor != null)
        {
            m = (Match)ctor.Invoke(null);
        }
        else
        {
            m = (Match)FormatterServices.GetUninitializedObject(matchType);
        }
        matchType.GetProperty("Id")?.SetValue(m, MatchId.Create(matchId));
        matchType.GetProperty("HomeClubId")?.SetValue(m, ClubId.Create(homeClubId));
        matchType.GetProperty("AwayClubId")?.SetValue(m, ClubId.Create(awayClubId));
        matchType.GetProperty("RoundNumber")?.SetValue(m, round);
        matchType.GetProperty("IsPlayed")?.SetValue(m, isPlayed);
        // Set any other required properties here if your domain requires them
        return m;
    }
}
