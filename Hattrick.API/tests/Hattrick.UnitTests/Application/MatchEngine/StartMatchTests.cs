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

namespace Hattrick.UnitTests.Application.MatchEngine;

public class StartMatchTests
{
    // Stable, real GUID strings (keep these deterministic across runs)
    private const string MatchId_PlayedLive = "0f7a2f6a-5a2a-4d0c-9e9b-3f0a7a6a6a01";
    private const string MatchId_Live       = "0f7a2f6a-5a2a-4d0c-9e9b-3f0a7a6a6a02";
    private const string MatchId_Other1     = "0f7a2f6a-5a2a-4d0c-9e9b-3f0a7a6a6a03";
    private const string MatchId_Other2     = "0f7a2f6a-5a2a-4d0c-9e9b-3f0a7a6a6a04";

    private const string LeagueId_1         = "8b6b0d3e-9f4c-4d7c-9a3f-5a4a0c3b4d11";
    private const string LeagueId_2         = "8b6b0d3e-9f4c-4d7c-9a3f-5a4a0c3b4d22";

    private const string ClubA              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a01";
    private const string ClubB              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a02";
    private const string ClubC              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a03";
    private const string ClubD              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a04";
    private const string ClubE              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a05";
    private const string ClubF              = "2c2f1e74-0c0c-4e8d-9b0d-2a8a5a0c1a06";

    private readonly Mock<IMatchRepository> _matchRepository;
    private readonly Mock<ISeasonRepository> _seasonRepository;
    private readonly Mock<IUnitOfWork> _uow;
    private readonly Mock<IFindClubWithPlayersByIdQuery> _query;
    private readonly Mock<IMatchSimulationService> _matchSimulationService;
    private readonly Mock<ILogger<StartMatch>> _logger;
    private readonly StartMatch _sut;

    public StartMatchTests()
    {
        _matchRepository = new Mock<IMatchRepository>();
        _seasonRepository = new Mock<ISeasonRepository>();
        _uow = new Mock<IUnitOfWork>();
        _query = new Mock<IFindClubWithPlayersByIdQuery>();
        _matchSimulationService = new Mock<IMatchSimulationService>();
        _logger = new Mock<ILogger<StartMatch>>();
        _sut = new StartMatch(
            _matchRepository.Object,
            _seasonRepository.Object,
            _uow.Object,
            _query.Object,
            _matchSimulationService.Object,
            _logger.Object);
    }

    [Fact]
    public async Task Execute_WhenLiveMatchAlreadyPlayed_Throws()
    {
        // Arrange
        var input = new StartMatchInput(ClubA, ClubB, null, null, MatchId_PlayedLive, true);
        var (playedMatch, actualMatchId) = CreateMatch(matchId: MatchId_PlayedLive, homeClubId: ClubA, awayClubId: ClubB, round: 1, isPlayed: true);
        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(playedMatch));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));
    }

    [Fact]
    public async Task Execute_HappyPath_SimulatesLiveAndOtherMatches_UpdatesStandings_SavesAndCommits()
    {
        // Arrange
        var input = new StartMatchInput(ClubA, ClubB, CreateLineup("Home"), CreateLineup("Away"), MatchId_Live, true);
        var (liveMatch, liveMatchId) = CreateMatch(matchId: MatchId_Live, homeClubId: ClubA, awayClubId: ClubB, round: 7, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(liveMatch));

        _query.Setup(q => q.Fetch(ClubA)).ReturnsAsync(CreateClubData(ClubA, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubB)).ReturnsAsync(CreateClubData(ClubB, LeagueId_1));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Club>(), It.IsAny<Club>(), true))
            .ReturnsAsync((MatchId matchId, Club homeClub, Club awayClub, bool isRealTime) => 
                {
                    var result = CreateResult(matchId: matchId.Value, homeScore: 2, awayScore: 1);
                    // Setup repository to return the live match when the application tries to find it by the result's GUID
                    _matchRepository
                        .Setup(r => r.ById(It.Is<MatchId>(m => m.Value == result.Events.First().MatchId)))
                        .ReturnsAsync(Optional.Of(liveMatch));
                    return result;
                });

        var (otherMatch1, otherMatchId1) = CreateMatch(matchId: MatchId_Other1, homeClubId: ClubC, awayClubId: ClubD, round: 7, isPlayed: false);
        var (otherMatch2, otherMatchId2) = CreateMatch(matchId: MatchId_Other2, homeClubId: ClubE, awayClubId: ClubF, round: 7, isPlayed: false);

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(7, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(new List<Hattrick.Domain.Matches.Match> { otherMatch1, otherMatch2 }));

        _query.Setup(q => q.Fetch(ClubC)).ReturnsAsync(CreateClubData(ClubC, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubD)).ReturnsAsync(CreateClubData(ClubD, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubE)).ReturnsAsync(CreateClubData(ClubE, LeagueId_2));
        _query.Setup(q => q.Fetch(ClubF)).ReturnsAsync(CreateClubData(ClubF, LeagueId_2));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Club>(), It.IsAny<Club>(), false))
            .ReturnsAsync((MatchId matchId, Club homeClub, Club awayClub, bool isRealTime) => 
                {
                    var result = CreateResult(matchId: matchId.Value, homeScore: 0, awayScore: 0);
                    // Setup repository to return the other match when the application tries to find it by the result's GUID
                    _matchRepository
                        .Setup(r => r.ById(It.Is<MatchId>(m => m.Value == result.Events.First().MatchId)))
                        .ReturnsAsync(Optional.Of(otherMatch1));
                    return result;
                });

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Club>(), It.IsAny<Club>(), false))
            .ReturnsAsync((MatchId matchId, Club homeClub, Club awayClub, bool isRealTime) => 
                {
                    var result = CreateResult(matchId: matchId.Value, homeScore: 1, awayScore: 3);
                    // Setup repository to return the other match when the application tries to find it by the result's GUID
                    _matchRepository
                        .Setup(r => r.ById(It.Is<MatchId>(m => m.Value == result.Events.First().MatchId)))
                        .ReturnsAsync(Optional.Of(otherMatch2));
                    return result;
                });

        var seasonLeague1 = Season.Create(LeagueId.Create(LeagueId_1), 2024, new List<MatchId>());
        var seasonLeague2 = Season.Create(LeagueId.Create(LeagueId_2), 2024, new List<MatchId>());

        _seasonRepository
            .Setup(r => r.ByLeagueId(It.Is<LeagueId>(l => l.Value == LeagueId_1)))
            .ReturnsAsync(Optional.Of(seasonLeague1));

        _seasonRepository
            .Setup(r => r.ByLeagueId(It.Is<LeagueId>(l => l.Value == LeagueId_2)))
            .ReturnsAsync(Optional.Of(seasonLeague2));

        _matchRepository.Setup(r => r.Save(It.IsAny<Hattrick.Domain.Matches.Match>())).Returns(Task.CompletedTask);
        _seasonRepository.Setup(r => r.Update(It.IsAny<Season>())).Returns(Task.CompletedTask);
        _uow.Setup(u => u.Do(It.IsAny<Func<Task>?>())).Returns(Task.CompletedTask);

        // Act
        var result = await _sut.Execute(input);

        // Assert
        Assert.Equal(7, result.RoundNumber);

        _matchSimulationService.Verify(
            s => s.SimulateMatchAsync(
                It.IsAny<MatchId>(),
                It.IsAny<Club>(),
                It.IsAny<Club>(),
                true),
            Times.Once);

        _matchSimulationService.Verify(
            s => s.SimulateMatchAsync(
                It.IsAny<MatchId>(),
                It.IsAny<Club>(),
                It.IsAny<Club>(),
                false),
            Times.Exactly(2));

        _matchRepository.Verify(r => r.Save(It.IsAny<Hattrick.Domain.Matches.Match>()), Times.Exactly(3));
        _seasonRepository.Verify(r => r.Update(It.IsAny<Season>()), Times.Exactly(2));
        _uow.Verify(u => u.Do(It.IsAny<Func<Task>?>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenNoOtherMatchesForRound_Throws()
    {
        // Arrange
        var input = new StartMatchInput(ClubA, ClubB, CreateLineup("Home"), CreateLineup("Away"), MatchId_Live, true);
        var (liveMatch, liveMatchId) = CreateMatch(matchId: MatchId_Live, homeClubId: ClubA, awayClubId: ClubB, round: 3, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(liveMatch));

        _query.Setup(q => q.Fetch(ClubA)).ReturnsAsync(CreateClubData(ClubA, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubB)).ReturnsAsync(CreateClubData(ClubB, LeagueId_1));

        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Club>(), It.IsAny<Club>(), true))
            .ReturnsAsync((MatchId matchId, Club homeClub, Club awayClub, bool isRealTime) => 
                CreateResult(matchId: liveMatchId, homeScore: 2, awayScore: 1));

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(3, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of<List<Hattrick.Domain.Matches.Match>>([]));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));
    }

    [Fact]
    public async Task Execute_WhenAnOtherMatchIsAlreadyPlayed_Throws()
    {
        // Arrange
        var input = new StartMatchInput(ClubA, ClubB, CreateLineup("Home"), CreateLineup("Away"), MatchId_Live, true);
        var (liveMatch, liveMatchId) = CreateMatch(matchId: MatchId_Live, homeClubId: ClubA, awayClubId: ClubB, round: 5, isPlayed: false);

        _matchRepository
            .Setup(r => r.ById(It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(liveMatch));

        _query.Setup(q => q.Fetch(ClubA)).ReturnsAsync(CreateClubData(ClubA, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubB)).ReturnsAsync(CreateClubData(ClubB, LeagueId_1));

        // Note: your original test sets "false" for live simulation; keeping as-is to match your intent.
        _matchSimulationService
            .Setup(s => s.SimulateMatchAsync(It.IsAny<MatchId>(), It.IsAny<Club>(), It.IsAny<Club>(), false))
            .ReturnsAsync((MatchId matchId, Club homeClub, Club awayClub, bool isRealTime) => 
                CreateResult(matchId: liveMatchId, homeScore: 2, awayScore: 1));

        var (alreadyPlayedOther, otherMatchId) = CreateMatch(matchId: MatchId_Other1, homeClubId: ClubC, awayClubId: ClubD, round: 5, isPlayed: true);

        _matchRepository
            .Setup(r => r.AllMatchesByRoundNumber(5, It.IsAny<MatchId>()))
            .ReturnsAsync(Optional.Of(new List<Hattrick.Domain.Matches.Match> { alreadyPlayedOther }));

        // Add missing mock setups for the other clubs
        _query.Setup(q => q.Fetch(ClubC)).ReturnsAsync(CreateClubData(ClubC, LeagueId_1));
        _query.Setup(q => q.Fetch(ClubD)).ReturnsAsync(CreateClubData(ClubD, LeagueId_1));

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.Execute(input));
    }

    // ------------------------
    // Test helpers
    // ------------------------

    private static Lineup CreateLineup(string clubName)
    {
        var players = new List<LineupPlayer>();

        for (int i = 0; i < 11; i++)
        {
            players.Add(LineupPlayer.Create(
                fullName: $"{clubName}-P{i}",
                positionOnPitch: PlayerPosition.CM,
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
            Tier = (Tier)1,
            tShirtColor = "Red",
            StadiumName = "Stadium",
            IsBackgroundClub = false,
            Balance = 1000,
            TransferBudget = 500,
            WageBudget = 500,
            SeasonGoal = "Midtable",
            PlayerCount = 11,
            Currency = "EUR",
            Players = CreatePlayers(currentClubId: id) // keep internal consistency
        };
    }

    private static List<PlayerData> CreatePlayers(string currentClubId)
    {
        var list = new List<PlayerData>();

        // Deterministic GUIDs per index (stable)
        for (int i = 0; i < 11; i++)
        {
            var playerId = i switch
            {
                0  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1000",
                1  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1001",
                2  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1002",
                3  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1003",
                4  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1004",
                5  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1005",
                6  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1006",
                7  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1007",
                8  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1008",
                9  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1009",
                _  => "c6a0b2f2-7d35-4b67-bbe2-8a5d6c0a1010",
            };

            list.Add(new PlayerData
            {
                Id = playerId,
                Information = new PlayerInformationData
                {
                    FullName = $"Player {i}",
                    NaturalPosition = PlayerPosition.CM,
                    FaceUrl = "face.png",
                    DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-25)),
                    Nationality = new CountryData { Name = "BE", IsoCode = "BE", FlagUrl = "flags/be.svg" },
                    HeightCm = 180,
                    WeightKg = 75,
                    PreferredFoot = PreferredFoot.Right,
                    SecondaryPosition = PlayerPosition.CM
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
                },
                TrainingLevel = 1,
                CurrentClubId = currentClubId,
                OverallRating = 50,
                ContractDurationSeasons = 3,
                ContractStart = DateOnly.FromDateTime(DateTime.UtcNow),
                ContractEnd = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(3)),
                IsOnTransferList = false,
                MarketValueAmount = 100000,
                MarketValueCurrency = "EUR",
                Titles = new List<string>()
            });
        }

        return list;
    }

    private static MatchResultResponse CreateResult(string matchId, int homeScore, int awayScore)
    {
        // Generate a valid GUID for the match events since the matchId might not be a valid GUID
        var validMatchId = Guid.NewGuid().ToString();
        
        // StartMatch reads:
        // - ownMatchId = ownMatchResult.Events.First().MatchId
        // - endData = result.Events.Last()
        // - endData.Data["homeScore"], ["awayScore"]
        var start = new MatchEventDto(
            validMatchId,
            0,
            "Start",
            new Dictionary<string, object>()
        );

        var end = new MatchEventDto(
            validMatchId,
            89,
            "End",
            new Dictionary<string, object>
            {
                ["homeScore"] = homeScore,
                ["awayScore"] = awayScore
            }
        );

        return new MatchResultResponse
        {
            Events = new List<MatchEventDto> { start, end },
            RoundNumber = 0
        };
    }

    [Obsolete("Obsolete")]
    private static (Hattrick.Domain.Matches.Match match, string actualId) CreateMatch(string matchId, string homeClubId, string awayClubId, int round, bool isPlayed)
    {
        // Use the static factory method to create a valid Match
        var match = Hattrick.Domain.Matches.Match.Create(
            ClubId.Create(homeClubId), 
            ClubId.Create(awayClubId), 
            round);

        // If the match should be played, update it with a score
        if (isPlayed)
        {
            match.UpdateAfterPlayed(0, 0); // Default score for played matches
        }

        return (match, match.Id.Value);
    }

    [Obsolete("Obsolete")]
    private static Hattrick.Domain.Matches.Match CreateMatchWithId(Hattrick.Domain.Matches.Match originalMatch, string newId)
    {
        // Create a new match with the specific ID using reflection
        var matchType = typeof(Hattrick.Domain.Matches.Match);
        var match = (Hattrick.Domain.Matches.Match)FormatterServices.GetUninitializedObject(matchType);
        
        // Set the ID using reflection
        var idProperty = matchType.GetProperty("Id", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        idProperty?.SetValue(match, MatchId.Create(newId));
        
        // Copy other properties from the original match
        matchType.GetProperty("HomeClubId")?.SetValue(match, originalMatch.HomeClubId);
        matchType.GetProperty("AwayClubId")?.SetValue(match, originalMatch.AwayClubId);
        matchType.GetProperty("RoundNumber")?.SetValue(match, originalMatch.RoundNumber);
        
        // Copy the played status and score if needed
        if (originalMatch.IsPlayed)
        {
            matchType.GetProperty("IsPlayed")?.SetValue(match, true);
            matchType.GetProperty("HomeGoals")?.SetValue(match, originalMatch.HomeGoals);
            matchType.GetProperty("AwayGoals")?.SetValue(match, originalMatch.AwayGoals);
        }

        return match;
    }
}
