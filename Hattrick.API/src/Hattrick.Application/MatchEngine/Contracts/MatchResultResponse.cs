using Hattrick.Domain.MatchEngine;

namespace Hattrick.Application.MatchEngine.Contracts;

public record MatchResultResponse(List<MatchEvent> Events);