using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Domain.MatchEngine;

public interface IMatchEventPublisher
{
    Task PublishEventAsync(MatchEvent matchEvent);
}