using System;
using System.Threading.Tasks;
using Aornis;
using Hattrick.Application.Clubs;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Exceptions;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Shared;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Hattrick.UnitTests.Application.Clubs;

public class FindClubByIdManagerIdTests
{
    private readonly Mock<IManagerRepository> _managerRepoMock = new();
    private readonly Mock<IFindClubWithPlayersByIdQuery> _clubQueryMock = new();
    private readonly Mock<ILogger> _loggerMock = new();
    private readonly FindClubByManagerId _sut;

    public FindClubByIdManagerIdTests()
    {
        _sut = new FindClubByManagerId(
            _managerRepoMock.Object,
            _clubQueryMock.Object,
            _loggerMock.Object
        );
    }

    private static FindClubByManagerIdInput CreateInput(string managerId = "550e8400-e29b-41d4-a716-446655440000")
        => new(managerId);

    private static ClubData CreateClubData(string clubId = "550e8400-e29b-41d4-a716-446655440001") => new ClubData {
        Id = clubId,
        Name = "FC Test",
        ShieldUrl = "url",
        LeagueId = "550e8400-e29b-41d4-a716-446655440002",
        Tier = (Hattrick.Domain.Clubs.Tier)1,
        tShirtColor = "Red",
        StadiumName = "Test Stadium",
        PlayerCount = 11,
        IsBackgroundClub = false,
        Players = null,
        Balance = 1000,
        TransferBudget = 500,
        WageBudget = 200,
        Currency = "EUR",
        SeasonGoal = "Win"
    };

    [Fact]
    public async Task Execute_WithValidManagerAndClub_ReturnsClubData()
    {
        var input = CreateInput();
        var manager = Manager.Create(
            new UserId("550e8400-e29b-41d4-a716-446655440000"),
            "ManagerName",
            Country.Create("Belgium", "BE")
        );
        manager.SignContract(
            new LeagueId("550e8400-e29b-41d4-a716-446655440002"),
            new Hattrick.Domain.Clubs.ClubId("550e8400-e29b-41d4-a716-446655440001")
        );
        var club = CreateClubData("550e8400-e29b-41d4-a716-446655440001");
        _managerRepoMock.Setup(r => r.ById(It.IsAny<ManagerId>())).ReturnsAsync(new Optional<Manager>(manager));
        _clubQueryMock.Setup(q => q.Fetch("550e8400-e29b-41d4-a716-446655440001")).ReturnsAsync(club);

        var result = await _sut.Execute(input);
        Assert.NotNull(result);
        Assert.Equal("550e8400-e29b-41d4-a716-446655440001", result!.Id);
        _loggerMock.Verify(x => x.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Usecase Invoked", StringComparison.Ordinal)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenManagerNotFound_ThrowsResourceNotFoundException_AndLogsError()
    {
        var input = CreateInput();
        _managerRepoMock.Setup(r => r.ById(It.IsAny<ManagerId>())).ReturnsAsync(Optional<Manager>.Empty);

        var ex = await Assert.ThrowsAsync<ResourceNotFoundException>(() => _sut.Execute(input));
        Assert.Contains("manager", ex.Message);
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains($"An error occurred during finding club by managerId {input.ManagerId}", StringComparison.Ordinal)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenClubNotFound_ThrowsResourceNotFoundException_AndLogsError()
    {
        var input = CreateInput();
        var manager = Manager.Create(
            new UserId("550e8400-e29b-41d4-a716-446655440000"),
            "ManagerName",
            Country.Create("Belgium", "BE")
        );
        manager.SignContract(
            new LeagueId("550e8400-e29b-41d4-a716-446655440001"),
            new ClubId("550e8400-e29b-41d4-a716-446655440002")
        );
        _managerRepoMock.Setup(r => r.ById(It.IsAny<ManagerId>())).ReturnsAsync(new Optional<Manager>(manager));
        _clubQueryMock.Setup(q => q.Fetch("550e8400-e29b-41d4-a716-446655440002")).ReturnsAsync((ClubData?)null);

        var ex = await Assert.ThrowsAsync<ResourceNotFoundException>(() => _sut.Execute(input));
        Assert.Contains("club", ex.Message);
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains($"An error occurred during finding club by managerId {input.ManagerId}", StringComparison.Ordinal)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }

    [Fact]
    public async Task Execute_WhenRepositoryThrows_Propagates_AndLogsError()
    {
        var input = CreateInput();
        var expected = new InvalidOperationException("DB error");
        _managerRepoMock.Setup(r => r.ById(It.IsAny<ManagerId>())).ThrowsAsync(expected);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.Execute(input));
        Assert.Same(expected, ex);
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains($"An error occurred during finding club by managerId {input.ManagerId}", StringComparison.Ordinal)),
            expected,
            It.IsAny<Func<It.IsAnyType, Exception?, string>>()), Times.Once);
    }
}