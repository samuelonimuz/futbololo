using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Application.MatchEngine.Contracts;

public class MatchResultResponse
{
    public List<MatchEvent> Events { get; set; } = new List<MatchEvent>();

    public MatchResultResponse()
    {
        
    }

    public MatchResultResponse(List<MatchEvent> events)
    {
        Events = events;
    }
}