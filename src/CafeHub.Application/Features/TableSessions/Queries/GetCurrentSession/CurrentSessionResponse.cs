namespace CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;

/// <summary>Current table session as seen by the guest. Orders are empty until M2 lands.</summary>
public sealed record CurrentSessionResponse(
    Guid SessionId,
    string TableCode,
    string TableName,
    string Status,
    DateTimeOffset OpenedAtUtc,
    DateTimeOffset ExpiresAtUtc,
    DateTimeOffset? ClosedAtUtc,
    IReadOnlyList<CafeHub.Application.Features.Orders.OrderSummaryResponse> Orders,
    decimal SubtotalAmount,
    decimal DiscountAmount,
    decimal PayableAmount,
    string? AppliedVoucherCode);
