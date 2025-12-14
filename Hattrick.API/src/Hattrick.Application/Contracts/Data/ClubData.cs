using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.Application.SquadDashboard;

public record ClubData
{
    public ClubData(string id, string name, string shieldUrl, string countryCode, string league, string tier, string tShirtColor, IEnumerable<Player> players, string stadiumName, bool isBackgroundClub)
    {
        Id = id;
        Name = name;
        ShieldUrl = shieldUrl;
        CountryCode = countryCode;
        League = league;
        Tier = tier;
        this.tShirtColor = tShirtColor;
        Players = players;
        StadiumName = stadiumName;
        IsBackgroundClub = isBackgroundClub;
    }

    public string Id { get; private set; }
    public string Name { get; private set; }
    public string ShieldUrl { get; private set; }
    public string CountryCode { get; private set; }
    public string League { get; private set; }
    public string Tier { get; private set; }
    public string tShirtColor { get; private set; }
    public IEnumerable<Player> Players { get; private set; }
    public string StadiumName { get; private set; }
    public bool IsBackgroundClub { get; private set; }
}