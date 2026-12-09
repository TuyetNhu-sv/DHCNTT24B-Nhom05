using CafeHub.Application.Common.Interfaces;

namespace CafeHub.Infrastructure.Time;

/// <summary>System clock. Persist UTC only; convert to local time in the presentation layer.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
