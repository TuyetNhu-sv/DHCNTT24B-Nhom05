using System.Globalization;
using CafeHub.Application.Common.Exceptions;
using CafeHub.Domain.Common;
using CafeHub.Domain.Orders;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CafeHub.WebApi.Middleware;

/// <summary>
/// Translates expected application failures into RFC 9457 ProblemDetails with a stable
/// <c>code</c> extension, and hides internal details for unexpected failures. The trace id
/// links the response to structured logs without exposing a stack trace.
/// </summary>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        var descriptor = Describe(exception);

        if (descriptor.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception {ErrorCode} for {Method} {Path}",
                descriptor.Code,
                httpContext.Request.Method,
                httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(
                "Request rejected with {ErrorCode} ({StatusCode}) for {Method} {Path}",
                descriptor.Code,
                descriptor.Status,
                httpContext.Request.Method,
                httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = descriptor.Status;

        if (exception is TooManyRequestsException tooManyRequests)
        {
            httpContext.Response.Headers.RetryAfter =
                tooManyRequests.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
        }

        var problemDetails = new ProblemDetails
        {
            Status = descriptor.Status,
            Title = descriptor.Title,
            Detail = descriptor.Detail,
            Instance = httpContext.Request.Path,
        };

        problemDetails.Extensions["code"] = descriptor.Code;
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (descriptor.Errors is { Count: > 0 })
        {
            problemDetails.Extensions["errors"] = descriptor.Errors;
        }

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
                Exception = exception,
            });
    }

    private static ProblemDescriptor Describe(Exception exception) => exception switch
    {
        ValidationException validation => new ProblemDescriptor(
            StatusCodes.Status400BadRequest,
            validation.Code,
            "Validation failed",
            validation.Message,
            validation.Errors),

        NotFoundException notFound => new ProblemDescriptor(
            StatusCodes.Status404NotFound,
            notFound.Code,
            "Resource not found",
            notFound.Message,
            null),

        ConflictException conflict => new ProblemDescriptor(
            StatusCodes.Status409Conflict,
            conflict.Code,
            "Request conflict",
            conflict.Message,
            null),

        GoneException gone => new ProblemDescriptor(
            StatusCodes.Status410Gone,
            gone.Code,
            "Resource is gone",
            gone.Message,
            null),

        OrderLockedException locked => new ProblemDescriptor(
            StatusCodes.Status409Conflict,
            locked.Code,
            "Order is locked",
            locked.Message,
            null),

        DomainException domain => new ProblemDescriptor(
            StatusCodes.Status409Conflict,
            "domain.invariant_violation",
            "Business rule violated",
            domain.Message,
            null),

        UnauthorizedException unauthorized => new ProblemDescriptor(
            StatusCodes.Status401Unauthorized,
            unauthorized.Code,
            "Authentication required",
            unauthorized.Message,
            null),

        ForbiddenAccessException forbidden => new ProblemDescriptor(
            StatusCodes.Status403Forbidden,
            forbidden.Code,
            "Access denied",
            forbidden.Message,
            null),

        TooManyRequestsException tooManyRequests => new ProblemDescriptor(
            StatusCodes.Status429TooManyRequests,
            tooManyRequests.Code,
            "Too many requests",
            tooManyRequests.Message,
            null),

        UnauthorizedAccessException => new ProblemDescriptor(
            StatusCodes.Status401Unauthorized,
            "auth.required",
            "Authentication required",
            "Authentication is required.",
            null),

        _ => new ProblemDescriptor(
            StatusCodes.Status500InternalServerError,
            "server.unexpected_error",
            "Unexpected error",
            "An unexpected error occurred. Use the traceId to correlate with server logs.",
            null),
    };

    private sealed record ProblemDescriptor(
        int Status,
        string Code,
        string Title,
        string Detail,
        IReadOnlyDictionary<string, string[]>? Errors);
}
