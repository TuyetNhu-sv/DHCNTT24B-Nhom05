namespace CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;

/// <summary>Payload returned after scanning a table QR code.</summary>
public sealed record EnterTableSessionResponse(
    Guid SessionId,
    string SessionToken,
    DateTimeOffset ExpiresAtUtc,
    bool IsNewSession,
    string TableCode,
    string TableName);
