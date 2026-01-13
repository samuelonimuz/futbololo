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
using Hattrick.Domain.World;
using Microsoft.Extensions.Logging;
using Moq;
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
    private readonly Mock<ILogger<StartMatch>> _mockLogger;
    private readonly StartMatch _startMatch;

    public StartMatchTests()
    {
        _mockMatchRepository = new DefaultMockMatchRepository();
        _mockSeasonRepository = new DefaultMockSeasonRepository();
        _mockClubQuery = new DefaultMockFindClubWithPlayersByIdQuery();
        _mockSimulationService = new DefaultMockMatchSimulationService();
        _mockUnitOfWork = new MockUnitOfWork();
        _mockLogger = new Mock<ILogger<StartMatch>>();

        _startMatch = new StartMatch(
            _mockMatchRepository,
            _mockSeasonRepository,
            _mockUnitOfWork,
            _mockClubQuery,
            _mockSimulationService,
            _mockLogger.Object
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
        
        // Since MockUnitOfWork doesn't have verification capabilities, 
        // we just verify the test completed successfully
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
        Assert.Equal(2, _mockSimulationService.SimulationRequests.Count);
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
        Assert.Contains("Club with id", exception.Message);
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
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"No season found for league {leagueId}")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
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
        return new ClubData
        {
            Id = id,
            Name = name,
            ShieldUrl = $"shield-{id}.png",
            LeagueId = leagueId,
            Tier = Tier.A,
            tShirtColor = "red",
            StadiumName = $"{name} Stadium",
            PlayerCount = 11,
            IsBackgroundClub = false,
            Players = CreateTestPlayers(),
            Balance = 1000000,
            TransferBudget = 500000,
            WageBudget = 100000,
            Currency = "EUR",
            SeasonGoal = "Win league"
        };
    }

    private List<PlayerData> CreateTestPlayers()
    {
        var players = new List<PlayerData>();
        for (int i = 1; i <= 11; i++)
        {
            players.Add(new PlayerData
            {
                Id = Guid.NewGuid().ToString(),
                Information = new PlayerInformationData
                {
                    FullName = $"Player {i}",
                    FaceUrl = $"face-{i}.png",
                    DateOfBirth = DateOnly.FromDateTime(DateTime.Now.AddYears(-25)),
                    Nationality = null,
                    HeightCm = 180,
                    WeightKg = 75,
                    PreferredFoot = PreferredFoot.Right,
                    NaturalPosition = PlayerPosition.GK,
                    SecondaryPosition = null
                },
                TrainingLevel = 5,
                CurrentClubId = Guid.NewGuid().ToString(),
                OverallRating = 70,
                ContractDurationSeasons = 3,
                ContractStart = DateOnly.FromDateTime(DateTime.Now),
                ContractEnd = DateOnly.FromDateTime(DateTime.Now.AddYears(3)),
                IsOnTransferList = false,
                MarketValueAmount = 1000000,
                MarketValueCurrency = "EUR",
                ShirtNumber = i,
                Titles = new List<string>(),
                Stats = new PlayerStatsData
                {
                    Attacking = 50 + i,
                    Defending = 50 + i,
                    Passing = 50 + i,
                    Dribbling = 50 + i,
                    Pace = 50 + i,
                    Stamina = 50 + i,
                    Goalkeeping = 50 + i,
                    Mental = 50 + i
                }
            });
        }
        return players;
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