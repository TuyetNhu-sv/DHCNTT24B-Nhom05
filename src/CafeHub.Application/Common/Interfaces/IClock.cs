namespace CafeHub.Application.Common.Interfaces;

/// <summary>Abstraction over the system clock so time-dependent behavior stays testable.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
