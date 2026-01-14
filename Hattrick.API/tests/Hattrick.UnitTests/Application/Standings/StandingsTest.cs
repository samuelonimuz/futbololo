using Hattrick.Application.Standings;
using Hattrick.Application.Standings.Contracts;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.UnitTests.Shared;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;
using Xunit;

namespace Hattrick.UnitTests.Application.Standings;

public class StandingsTest
{
	private class FakeStandingsQuery : IFindStandingsByLeagueIdQuery
	{
		private readonly List<TableEntryData> _data;
		public FakeStandingsQuery(List<TableEntryData> data) => _data = data;
		public Task<List<TableEntryData>?> Fetch(string leagueId, int year) => Task.FromResult<List<TableEntryData>?>(_data);
	}

	private class FakeMatchesQuery : IFindMatchesByLeagueIdQuery
	{
		private readonly List<MatchData> _data;
		public FakeMatchesQuery(List<MatchData> data) => _data = data;
		public Task<List<MatchData>?> Fetch(string leagueId) => Task.FromResult<List<MatchData>?>(_data);
	}

	[Fact]
	public async Task FindStandingsByLeagueId_ReturnsMappedResult_AndLogs()
	{
		// Arrange
		var table = new List<TableEntryData>
		{
			new TableEntryData { ClubId = "c1", ClubName = "One", Won = 1, Drawn = 0, Lost = 0, GoalsFor = 2, GoalsAgainst = 1, Points = 3, Position = 1 },
			new TableEntryData { ClubId = "c2", ClubName = "Two", Won = 0, Drawn = 1, Lost = 0, GoalsFor = 1, GoalsAgainst = 1, Points = 1, Position = 2 }
		};

		var fakeQuery = new FakeStandingsQuery(table);
		var logger = new DefaultMockTestLogger<FindStandingsByLeagueId>();
		var useCase = new FindStandingsByLeagueId(fakeQuery, logger);

		// Act
		var result = await useCase.Execute(new FindStandingsByLeagueIdInput("league-x", 2024));

		// Assert
		Assert.NotNull(result);
		Assert.Equal(2, result.Standings.Count);
		Assert.Contains(result.Standings, s => s.ClubId == "c1");
		Assert.Contains(logger.LoggedMessages, m => m.Contains("FindStandingsByLeagueId Use Case Invoked"));
	}

	[Fact]
	public async Task FindMatchesByLeagueId_ReturnsFixtures_AndLogs()
	{
		// Arrange
		var matches = new List<MatchData>
		{
			new MatchData { Id = "m1", HomeClubId = "c1", HomeClubName = "One", AwayClubId = "c2", AwayClubName = "Two", IsPlayed = false, HomeGoals = 0, AwayGoals = 0, RoundNumber = 1 }
		};

		var fakeQuery = new FakeMatchesQuery(matches);
		var logger = new DefaultMockTestLogger<FindMatchesByLeagueId>();
		var useCase = new FindMatchesByLeagueId(fakeQuery, logger);

		// Act
		var result = await useCase.Execute(new FindMatchesByLeagueIdInput("league-x"));

		// Assert
		Assert.NotNull(result);
		Assert.Single(result.Fixtures);
		Assert.Equal("m1", result.Fixtures[0].Id);
		Assert.Contains(logger.LoggedMessages, m => m.Contains("FindFixturesByLeagueId Use Case Invoked"));
	}
}