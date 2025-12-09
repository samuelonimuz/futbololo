using Hattrick.Domain.MatchEngine;
using Microsoft.AspNetCore.SignalR;

namespace Hattrick.Infrastructure.WebApi.Hubs;

public class SignalRMatchEventPublisher(IHubContext<MatchHub, IMatchHubClient> hubContext) : IMatchEventPublisher
{
    private async Task PublishMatchGoalEventAsync(MatchEvent matchEvent)
    {
        if (matchEvent is GoalEvent goalEvent)
        {
            await hubContext.Clients.All.GoalEvent(
                goalEvent.ScoringTeam, 
                goalEvent.Scorer, 
                goalEvent.Minute);
        }
        else
        {
            // Log error of throw exception
            throw new ArgumentException("Expected GoalEvent", nameof(matchEvent));
        }
    }
        
    // public async Task PublishMatchEventsAsync(IEnumerable<MatchEvent> matchEvents)
    // {
    //     foreach (var matchEvent in matchEvents)
    //     {
    //         await PublishMatchEventAsync(matchEvent);
    //     }
    // }

    public async Task PublishEventAsync(MatchEvent matchEvent)
    {
        switch (matchEvent.EventType)
        {
            case "Goal": await PublishMatchGoalEventAsync(matchEvent);
                break;
        };
        
    }
}