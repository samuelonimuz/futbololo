using System;
using System.Linq;
using System.Collections.Generic;
using Hattrick.Application.Services;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Xunit;

namespace Hattrick.UnitTests.Application.Services;

public class FixtureSchedulingServiceTests
{
	[Fact]
	public void GenerateFixtures_EvenNumber_ReturnsExpectedMatches()
	{
		// Arrange
		int n = 4;
		var clubs = Enumerable.Range(0, n)
			.Select(_ => new ClubId(Guid.NewGuid().ToString()))
			.ToList();

		// Act
		var matches = FixtureSchedulingService.GenerateFixtures(clubs);

		// Assert: total matches = n * (n - 1)
		Assert.Equal(n * (n - 1), matches.Count);

		// No match should have same home and away
		Assert.All(matches, m => Assert.NotEqual(m.HomeClubId, m.AwayClubId));

		// Round numbers should fall into 1..2*(n-1)
		int minRound = matches.Min(m => m.RoundNumber);
		int maxRound = matches.Max(m => m.RoundNumber);
		Assert.InRange(minRound, 1, int.MaxValue);
		Assert.InRange(maxRound, 1, 2 * (n - 1));

		// Each unordered pair should appear exactly twice (home/away)
		var pairCounts = new Dictionary<string, int>();
		foreach (var m in matches)
		{
			var a = m.HomeClubId.ToString();
			var b = m.AwayClubId.ToString();
			var key = string.Compare(a, b, StringComparison.Ordinal) < 0 ? a + "|" + b : b + "|" + a;
			pairCounts[key] = pairCounts.GetValueOrDefault(key) + 1;
		}

		int expectedPairs = n * (n - 1) / 2;
		Assert.Equal(expectedPairs, pairCounts.Count);
		Assert.All(pairCounts.Values, v => Assert.Equal(2, v));
	}

	[Fact]
	public void GenerateFixtures_OddNumber_ThrowsArgumentException()
	{
		// Arrange
		var clubs = new List<ClubId>
		{
			new ClubId(Guid.NewGuid().ToString()),
			new ClubId(Guid.NewGuid().ToString()),
			new ClubId(Guid.NewGuid().ToString())
		};

		// Act & Assert
		Assert.Throws<ArgumentException>(() => FixtureSchedulingService.GenerateFixtures(clubs));
	}
}