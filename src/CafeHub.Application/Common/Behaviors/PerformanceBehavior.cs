using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CafeHub.Application.Common.Behaviors;

/// <summary>
/// Warns when a request takes longer than the threshold. The threshold is a starting point;
/// tune it per deployment once real latency data exists.
/// </summary>
public sealed class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly TimeSpan Threshold = TimeSpan.FromMilliseconds(500);

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var startedAt = Stopwatch.GetTimestamp();
        var response = await next(cancellationToken);
        var elapsed = Stopwatch.GetElapsedTime(startedAt);

        if (elapsed > Threshold)
        {
            logger.LogWarning(
                "Slow request {RequestName} took {ElapsedMilliseconds:0.0} ms (threshold {ThresholdMilliseconds} ms)",
                typeof(TRequest).Name,
                elapsed.TotalMilliseconds,
                Threshold.TotalMilliseconds);
        }

        return response;
    }
}
