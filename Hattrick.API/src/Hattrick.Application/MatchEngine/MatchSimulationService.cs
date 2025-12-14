using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.MatchEngine;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Application.MatchEngine;

public class MatchSimulationService(IMatchEventPublisher eventPublisher) : IMatchSimulationService
{
    private readonly Domain.MatchEngine.MatchEngine _matchEngine = new(new MatchSimulationConfig());

    private async Task SimulateRealTimeMatchAsync(MatchId matchId, Club clubHome, Club clubAway, Lineup lineupA, Lineup lineupB)
    {
        var events = _matchEngine.SimulateMatch(matchId, clubHome, clubAway, lineupA, lineupB);
        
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
    }

    public async Task<MatchResultResponse> SimulateMatchAsync(MatchId matchId, Club clubHome, Club clubAway, Lineup lineupA, Lineup lineupB, bool realTime = true)
    {
        MatchResultResponse result = new MatchResultResponse();
        
        if (realTime)
        {
            // Real-time simulatie met live events
            await SimulateRealTimeMatchAsync(matchId, clubHome, clubAway, lineupA, lineupB);
        }
        else
        {
            // Instant simulatie (voor testen/backend)
            List<MatchEvent> events = _matchEngine.SimulateMatch(matchId, clubHome, clubAway, lineupA, lineupB);
            // await _eventPublisher.PublishMatchEventsAsync(events);
            result.Events = events;
        }
        
        return result;  
    }
}