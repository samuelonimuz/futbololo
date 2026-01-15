using Hattrick.Application.Exceptions;
using Hattrick.Application.World;
using Hattrick.UnitTests.Shared;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Hattrick.UnitTests.Application.World;

public class FindLeagueByManagerIdTests
{
    private readonly WorldTestData _testData = new();
    private readonly DefaultMockFindLeagueByManagerIdQuery _query = new();
    private readonly DefaultMockTestLogger<FindLeagueByManagerId> _logger = new();
    private readonly FindLeagueByManagerId _useCase;

    public FindLeagueByManagerIdTests()
    {
        _useCase = new FindLeagueByManagerId(_query, _logger);
    }

    [Fact]
    public async Task Execute_WithValidManagerId_ReturnsLeagueData()
    {
        // Arrange
        var managerId = "manager-1";
        var leagueData = _testData.CreateLeagueData(
            leagueId: "league-1",
            name: "Premier League",
            shortName: "EPL"
        );
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("league-1", result.Id);
        Assert.Equal("Premier League", result.Name);
        Assert.Equal("EPL", result.ShortName);
        Assert.Contains(managerId, _query.QueriedManagerIds);
    }

    [Fact]
    public async Task Execute_WithValidManagerId_LogsInformation()
    {
        // Arrange
        var managerId = "manager-1";
        var leagueData = _testData.CreateLeagueData(leagueId: "league-1");
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.NotEmpty(_logger.LoggedMessages);
    }

    [Fact]
    public async Task Execute_WithValidManagerId_ReturnsCompleteLeagueData()
    {
        // Arrange
        var managerId = "manager-1";
        var leagueData = _testData.CreateLeagueData(
            leagueId: "league-1",
            name: "La Liga",
            shortName: "LL",
            countryName: "Spain",
            countryCode: "ESP",
            flagUrl: "https://example.com/spain.png",
            difficultyLevel: "Medium",
            type: "League",
            maxTeams: 20,
            promotionSlots: 2,
            relegationSlots: 3
        );
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("league-1", result.Id);
        Assert.Equal("La Liga", result.Name);
        Assert.Equal("LL", result.ShortName);
        Assert.Equal("Spain", result.CountryName);
        Assert.Equal("ESP", result.CountryCode);
        Assert.Equal("https://example.com/spain.png", result.FlagUrl);
        Assert.Equal("Medium", result.DifficultyLevel);
        Assert.Equal("League", result.Type);
        Assert.Equal(20, result.MaxTeams);
        Assert.Equal(2, result.PromotionSlots);
        Assert.Equal(3, result.RelegationSlots);
    }

    [Fact]
    public async Task Execute_WithNonExistentManagerId_ThrowsResourceNotFoundException()
    {
        // Arrange
        var managerId = "non-existent-manager";
        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<ResourceNotFoundException>(() => _useCase.Execute(input));
        Assert.Contains("No league found", ex.Message);
        Assert.Contains(managerId, ex.Message);
    }

    [Fact]
    public async Task Execute_WithEmptyManagerId_ThrowsResourceNotFoundException()
    {
        // Arrange
        var input = new AddFindLeagueByManagerIdInput("");

        // Act & Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => _useCase.Execute(input));
    }

    [Fact]
    public async Task Execute_WithDifferentLeagueTypes_ReturnsCorrectType()
    {
        // Arrange
        var managerId = "manager-cup";
        var cupLeagueData = _testData.CreateLeagueData(
            leagueId: "cup-1",
            name: "FA Cup",
            type: "Cup"
        );
        _query.AddLeagueData(managerId, cupLeagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Cup", result.Type);
    }

    [Fact]
    public async Task Execute_WithDifferentDifficultyLevels_ReturnsCorrectLevel()
    {
        // Arrange
        var managerId = "manager-easy";
        var easyLeagueData = _testData.CreateLeagueData(
            leagueId: "league-easy",
            name: "Easy League",
            difficultyLevel: "Easy"
        );
        _query.AddLeagueData(managerId, easyLeagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Easy", result.DifficultyLevel);
    }

    [Fact]
    public async Task Execute_CallsQueryWithCorrectManagerId()
    {
        // Arrange
        var managerId = "manager-verify-call";
        var leagueData = _testData.CreateLeagueData(leagueId: "league-1");
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        await _useCase.Execute(input);

        // Assert
        Assert.Contains(managerId, _query.QueriedManagerIds);
        Assert.Single(_query.QueriedManagerIds);
    }

    [Fact]
    public async Task Execute_WithMultipleCalls_QueriesCorrectManagerIds()
    {
        // Arrange
        var managerId1 = "manager-1";
        var managerId2 = "manager-2";
        var leagueData1 = _testData.CreateLeagueData(leagueId: "league-1");
        var leagueData2 = _testData.CreateLeagueData(leagueId: "league-2");
        
        _query.AddLeagueData(managerId1, leagueData1);
        _query.AddLeagueData(managerId2, leagueData2);

        // Act
        await _useCase.Execute(new AddFindLeagueByManagerIdInput(managerId1));
        await _useCase.Execute(new AddFindLeagueByManagerIdInput(managerId2));

        // Assert
        Assert.Equal(2, _query.QueriedManagerIds.Count);
        Assert.Contains(managerId1, _query.QueriedManagerIds);
        Assert.Contains(managerId2, _query.QueriedManagerIds);
    }

    [Fact]
    public async Task Execute_WithSpecialCharactersInManagerId_ReturnsLeagueData()
    {
        // Arrange
        var managerId = "manager-with-special-chars-123_ABC";
        var leagueData = _testData.CreateLeagueData(leagueId: "league-1");
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task Execute_WithLargeMaxTeamCount_ReturnsCorrectData()
    {
        // Arrange
        var managerId = "manager-large-league";
        var leagueData = _testData.CreateLeagueData(
            leagueId: "league-1",
            name: "Massive League",
            maxTeams: 100,
            promotionSlots: 10,
            relegationSlots: 10
        );
        _query.AddLeagueData(managerId, leagueData);

        var input = new AddFindLeagueByManagerIdInput(managerId);

        // Act
        var result = await _useCase.Execute(input);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(100, result.MaxTeams);
        Assert.Equal(10, result.PromotionSlots);
        Assert.Equal(10, result.RelegationSlots);
    }
}