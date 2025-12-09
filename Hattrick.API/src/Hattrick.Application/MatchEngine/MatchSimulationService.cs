using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.MatchEngine;

namespace Hattrick.Application.MatchEngine;

public class MatchSimulationService(IMatchEventPublisher eventPublisher) : IMatchSimulationService
{
    private readonly Domain.MatchEngine.MatchEngine _matchEngine = new(new MatchSimulationConfig());

    private async Task SimulateRealTimeMatchAsync(string matchId, Lineup lineupA, Lineup lineupB)
    {
        var events = _matchEngine.SimulateMatch(lineupA, lineupB);
        
        for (int i = 1; i < _matchEngine.GetConfig().DurationMinutes; i++)
        {
            foreach (MatchEvent ev in events)
            {
                if (ev.Minute == i)
                {
                    await eventPublisher.PublishEventAsync(ev);
                }
            }
            
            await Task.Delay(300); // .3 seconde per minuut
        }
    }

    public async Task<MatchResultResponse> SimulateMatchAsync(string matchId, Lineup lineupA, Lineup lineupB, bool realTime = true)
    {
        MatchResultResponse result = new MatchResultResponse();
        
        if (realTime)
        {
            // Real-time simulatie met live events
            await SimulateRealTimeMatchAsync(matchId, lineupA, lineupB);
        }
        else
        {
            // Instant simulatie (voor testen/backend)
            var events = _matchEngine.SimulateMatch(lineupA, lineupB);
            // await _eventPublisher.PublishMatchEventsAsync(events);
            result.Events = events.ToList();
        }
        
        return result;  
    }
}