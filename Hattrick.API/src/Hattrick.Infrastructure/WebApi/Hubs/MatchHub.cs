using Microsoft.AspNetCore.SignalR;

namespace Hattrick.Infrastructure.WebApi.Hubs;

public class MatchHub : Hub<IMatchHubClient>
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Client(Context.ConnectionId).Connected($"Connected to MatchHub!");
        await base.OnConnectedAsync();
    }
}

public interface IMatchHubClient
{
    Task Connected(string message);
    Task StartMatchEvent(string teamLeft, string teamRight);
    Task RedCardEvent(string team, string playerName, int minute);
    Task YellowCardEvent(string team, string playerName, int minute);
    Task GoalEvent(string scoringTeam, string playerName, int minute);
    Task EndMatchEvent(int homeScore, int awayScore, double ballPossessionHome, double ballPossessionAway);
    Task MinuteEvent(int minute);

}