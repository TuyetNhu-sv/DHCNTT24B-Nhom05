using System.Diagnostics;
using CafeHub.Application.Common.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CafeHub.Application.Common.Behaviors;

/// <summary>
/// First behavior in the pipeline: logs the request name and duration. Request payloads are
/// never logged because they can contain personal data; only the type name is written.
/// </summary>
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        logger.LogInformation("Handling {RequestName}", requestName);

        var startedAt = Stopwatch.GetTimestamp();
        try
        {
            var response = await next(cancellationToken);
            logger.LogInformation(
                "Handled {RequestName} in {ElapsedMilliseconds:0.0} ms",
                requestName,
                Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
            return response;
        }
        catch (AppException exception)
        {
            logger.LogWarning(
                exception,
                "Request {RequestName} rejected with {ErrorCode} after {ElapsedMilliseconds:0.0} ms",
                requestName,
                exception.Code,
                Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Request {RequestName} failed after {ElapsedMilliseconds:0.0} ms",
                requestName,
                Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
            throw;
        }
    }
}
