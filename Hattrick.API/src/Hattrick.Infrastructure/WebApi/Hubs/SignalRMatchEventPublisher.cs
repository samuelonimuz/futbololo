using Hattrick.Domain.MatchEngine;
using Hattrick.Domain.Matches.MatchEvents;
using Microsoft.AspNetCore.SignalR;

namespace Hattrick.Infrastructure.WebApi.Hubs;

public class SignalRMatchEventPublisher(IHubContext<MatchHub, IMatchHubClient> hubContext) : IMatchEventPublisher
{
        
    // public async Task PublishMatchEventsAsync(IEnumerable<MatchEvent> matchEvents)
    // {
    //     foreach (var matchEvent in matchEvents)
    //     {
    //         await PublishMatchEventAsync(matchEvent);
    //     }
    // }

    public async Task PublishEventAsync(MatchEvent matchEvent)
    {
        switch (matchEvent)
        {
            case GoalEvent goalEv:
                await hubContext.Clients.All.GoalEvent(
                    goalEv.ScoringTeam, 
                    goalEv.Scorer, 
                    goalEv.Minute);
                break;
            case MinuteEvent minuteEv:
                await hubContext.Clients.All.MinuteEvent(
                    minuteEv.Minute);
                break;
            case StartMatchEvent startEv:
                await hubContext.Clients.All.StartMatchEvent(startEv.TeamLeft, startEv.TeamRight);
                break;
            case YellowCardEvent yellowCardEv:
                await hubContext.Clients.All.YellowCardEvent(yellowCardEv.Team, yellowCardEv.Player, yellowCardEv.Minute);
                break;
            case EndMatchEvent endEv:
                await hubContext.Clients.All.EndMatchEvent(endEv.HomeScore, endEv.AwayScore, endEv.BallPossessionHome, endEv.BallPossessionAway);
                break;
            default:
                // Log error of throw exception
                throw new ArgumentException("Event type not yet implemented", nameof(matchEvent));
        }
        
    }
}