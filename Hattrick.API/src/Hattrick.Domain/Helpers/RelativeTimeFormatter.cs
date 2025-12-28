namespace Hattrick.Domain.Helpers;

public static class RelativeTimeFormatter
{
    public static string ToRelative(DateTime fromUtc, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        var span = now - fromUtc;

        if (span.TotalSeconds < 60)
            return "just now";

        if (span.TotalMinutes < 60)
            return $"{(int)span.TotalMinutes}m ago";

        if (span.TotalHours < 24)
            return $"{(int)span.TotalHours}h ago";

        var days = (int)span.TotalDays;
        var hours = span.Hours;

        return hours > 0
            ? $"{days}d {hours}h ago"
            : $"{days}d ago";
    }
}