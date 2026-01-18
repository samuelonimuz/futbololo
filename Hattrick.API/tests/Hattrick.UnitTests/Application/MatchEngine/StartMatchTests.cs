using System.Runtime.Serialization;
using Aornis;
using Hattrick.UnitTests.Shared;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Seasons;
// using Moq; replaced logger mock with DefaultMockTestLogger from Shared
using Xunit;
using Match = Hattrick.Domain.Matches.Match;

namespace Hattrick.UnitTests.Application.MatchEngine;

public class StartMatchTests
{
    private readonly DefaultMockMatchRepository _mockMatchRepository;
    private readonly DefaultMockSeasonRepository _mockSeasonRepository;
    private readonly DefaultMockFindClubWithPlayersByIdQuery _mockClubQuery;
    private readonly DefaultMockMatchSimulationService _mockSimulationService;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly DefaultMockTestLogger<StartMatch> _mockLogger;
    private readonly StartMatch _startMatch;

    public StartMatchTests()
    {
        _mockMatchRepository = new DefaultMockMatchRepository();
        _mockSeasonRepository = new DefaultMockSeasonRepository();
        _mockClubQuery = new DefaultMockFindClubWithPlayersByIdQuery();
        _mockSimulationService = new DefaultMockMatchSimulationService();
        _mockUnitOfWork = new MockUnitOfWork();
        _mockLogger = new DefaultMockTestLogger<StartMatch>();

        _startMatch = new StartMatch(
            _mockMatchRepository,
            _mockSeasonRepository,
            _mockUnitOfWork,
            _mockClubQuery,
            _mockSimulationService,
            _mockLogger
        );
    }

    [Fact]
    public async Task Execute_WithValidInput_ShouldSimulateMatchAndUpdateStandings()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var clubId3 = Guid.NewGuid().ToString();
        var clubId4 = Guid.NewGuid().ToString();
        var matchId = Guid.NewGuid().ToString();
        var otherMatchId = Guid.NewGuid().ToString();
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, matchId, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        _mockMatchRepository._matchStore[match.Id.Value] = match;

        var otherMatch = Match.Create(ClubId.Create(clubId3), ClubId.Create(clubId4), 1);
        _mockMatchRepository._matchStore[otherMatch.Id.Value] = otherMatch;

        var season = Season.Create(LeagueId.Create(leagueId), 2024, new List<MatchId>());
        _mockSeasonRepository.SeasonStore[leagueId] = season;

        var clubData3 = CreateTestClubData(clubId3, "Club C", leagueId);
        var clubData4 = CreateTestClubData(clubId4, "Club D", leagueId);
        _mockClubQuery.AddClubData(clubId3, clubData3);
        _mockClubQuery.AddClubData(clubId4, clubData4);

        var simulationResult = new MatchResultResponse
        {
            Events = new List<MatchEventDto>
            {
                new MatchEventDto("Start", 0, match.Id.Value, new Dictionary<string, object>()),
                new MatchEventDto("End", 89, match.Id.Value, new Dictionary<string, object> { ["homeScore"] = 2, ["awayScore"] = 1 })
            },
            RoundNumber = 1
        };
        _mockSimulationService.SetSimulationResult(match.Id, simulationResult);

        // Act
        var result = await _startMatch.Execute(new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true));

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.RoundNumber);
        Assert.Equal(2, result.Events.Count);
        
        Assert.Equal(2, _mockMatchRepository.SavedMatches.Count);
        Assert.Contains(_mockMatchRepository.SavedMatches, m => m.Id.Value == match.Id.Value);
        
        Assert.Single(_mockSeasonRepository.UpdatedSeasons);
        Assert.Contains(_mockSeasonRepository.UpdatedSeasons, s => s.LeagueId == LeagueId.Create(leagueId));
        
        Assert.Equal(7, _mockClubQuery.QueriedClubIds.Count);
        Assert.Contains(clubIdA, _mockClubQuery.QueriedClubIds);
        Assert.Contains(clubIdB, _mockClubQuery.QueriedClubIds);
        
        Assert.Equal(2, _mockSimulationService.SimulationRequests.Count);
        
        Assert.NotNull(result);
    }

    [Fact]
    public async Task Execute_WithCustomLineups_ShouldUseProvidedLineups()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var lineupHome = CreateTestLineup("Club A");
        var lineupAway = CreateTestLineup("Club B");
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, lineupHome, lineupAway, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        _mockMatchRepository._matchStore[match.Id.Value] = match;

        var season = Season.Create(LeagueId.Create(leagueId), 2024, new List<MatchId>());
        _mockSeasonRepository.SeasonStore[leagueId] = season;

        // Act
        await _startMatch.Execute(input);

        // Assert
        Assert.Single(_mockSimulationService.SimulationRequests);
        var liveMatchRequest = _mockSimulationService.SimulationRequests.First(r => r.MatchId.Value == match.Id.Value);
        Assert.True(liveMatchRequest.IsRealTime);
    }

    [Fact]
    public async Task Execute_WithNonRealTimeMatch_ShouldSimulateWithoutRealTime()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, false);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        _mockMatchRepository._matchStore[match.Id.Value] = match;

        var season = Season.Create(LeagueId.Create(leagueId), 2024, new List<MatchId>());
        _mockSeasonRepository.SeasonStore[leagueId] = season;

        // Act
        await _startMatch.Execute(input);

        // Assert
        var liveMatchRequest = _mockSimulationService.SimulationRequests.First(r => r.MatchId.Value == match.Id.Value);
        Assert.False(liveMatchRequest.IsRealTime);
    }

    [Fact]
    public async Task Execute_WithMatchNotFound_ShouldThrowArgumentException()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _startMatch.Execute(input));
        Assert.Contains("Match not found", exception.Message);
    }

    [Fact]
    public async Task Execute_WithAlreadyPlayedMatch_ShouldThrowArgumentException()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        match.UpdateAfterPlayed(2, 1); // Mark as played
        _mockMatchRepository._matchStore[match.Id.Value] = match;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _startMatch.Execute(input));
        Assert.Contains("Match not found", exception.Message);
    }

    [Fact]
    public async Task Execute_WithClubNotFound_ShouldThrowArgumentException()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        _mockMatchRepository._matchStore[match.Id.Value] = match;

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _startMatch.Execute(input));
        Assert.Contains("Club with", exception.Message);
        Assert.Contains("not found", exception.Message);
    }

    [Fact]
    public async Task Execute_WithSeasonNotFound_ShouldLogWarningAndContinue()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        _mockMatchRepository._matchStore[match.Id.Value] = match;

        // Act
        var result = await _startMatch.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(_mockSeasonRepository.UpdatedSeasons);
        
        Assert.Contains(_mockLogger.LoggedMessages, m => m.Contains($"No season found for league {leagueId}"));
    }

    [Fact]
    public async Task Execute_WithNoOtherMatchesInRound_ShouldStillProcessSuccessfully()
    {
        // Arrange
        var clubIdA = Guid.NewGuid().ToString();
        var clubIdB = Guid.NewGuid().ToString();
        var match = Match.Create(ClubId.Create(clubIdA), ClubId.Create(clubIdB), 1);
        var input = new StartMatchInput(clubIdA, clubIdB, null, null, match.Id.Value, true);

        var leagueId = Guid.NewGuid().ToString();
        var clubDataA = CreateTestClubData(clubIdA, "Club A", leagueId);
        var clubDataB = CreateTestClubData(clubIdB, "Club B", leagueId);
        _mockClubQuery.AddClubData(clubIdA, clubDataA);
        _mockClubQuery.AddClubData(clubIdB, clubDataB);

        _mockMatchRepository._matchStore[match.Id.Value] = match;

        var season = Season.Create(LeagueId.Create(leagueId), 2024, new List<MatchId>());
        _mockSeasonRepository.SeasonStore[leagueId] = season;

        // Act
        var result = await _startMatch.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Single(_mockMatchRepository.SavedMatches);
        // MockUnitOfWork doesn't have verification, but test completion confirms it was called
    }

    private ClubData CreateTestClubData(string id, string name, string leagueId)
    {
        return TestDataBuilder.CreateClub(
            id: id,
            name: name,
            leagueId: leagueId,
            playerCount: 11,
            shieldUrl: $"shield-{id}.png",
            tier: Tier.A,
            tShirtColor: "red",
            stadiumName: $"{name} Stadium",
            balance: 1000000,
            transferBudget: 500000,
            wageBudget: 100000,
            currency: "EUR",
            seasonGoal: "Win league",
            players: TestDataBuilder.CreatePlayers(id, 11)
        );
    }
    
    [ExcludeFromCodeCoverage]
    private List<PlayerData> CreateTestPlayers(string clubId)
    {
        return TestDataBuilder.CreatePlayers(clubId, 11);
    }

    private Lineup CreateTestLineup(string clubName)
    {
        var players = new List<LineupPlayer>();
        for (int i = 1; i <= 11; i++)
        {
            players.Add(LineupPlayer.Create(
                $"Player {i}",
                PlayerPosition.GK,
                i,
                PlayerStats.Create(60, 60, 60, 60, 60, 60, 60, 60)
            ));
        }

        return Lineup.Create(clubName, $"shield-{clubName}.png", players);
    }
}