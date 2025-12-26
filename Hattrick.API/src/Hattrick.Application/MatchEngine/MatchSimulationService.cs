using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.MatchEngine;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Application.MatchEngine;

public class MatchSimulationService(IMatchEventPublisher eventPublisher) : IMatchSimulationService
{
    private readonly Domain.MatchEngine.MatchEngine _matchEngine = new(new MatchSimulationConfig());

    private async Task<MatchResultResponse> SimulateRealTimeMatchAsync(MatchId matchId, Club clubHome, Club clubAway)
    {
        var events = _matchEngine.SimulateMatch(matchId, clubHome, clubAway);
        
        for (int i = 0; i < _matchEngine.GetConfig().DurationMinutes; i++)
        {
            foreach (MatchEvent ev in events)
            {
                if (ev.Minute == i)
                {
                    await eventPublisher.PublishEventAsync(ev);
                }
            }
            
            await Task.Delay(100); // .1 seconde per minute
        }

        return new MatchResultResponse(events);
    }

    public async Task<MatchResultResponse> SimulateMatchAsync(MatchId matchId, Club clubHome, Club clubAway, bool realTime = true)
    {
        if (realTime)
        {
            // Real-time simulatie met live events
            MatchResultResponse result = await SimulateRealTimeMatchAsync(matchId, clubHome, clubAway);
            return result;
        }
        
        List<MatchEvent> events = _matchEngine.SimulateMatch(matchId, clubHome, clubAway);
        // await _eventPublisher.PublishMatchEventsAsync(events);
        return new MatchResultResponse(events);
        
    }
}