using CafeHub.Application.Common.Messaging;

namespace CafeHub.Application.Features.TableSessions.Queries.GetCurrentSession;

/// <summary>
/// Returns the session that owns the token sent in <c>X-Table-Session-Token</c>. The handler
/// rejects unknown tokens with 404 and closed or expired sessions with 410.
/// </summary>
public sealed record GetCurrentSessionQuery(string? SessionToken) : IQuery<CurrentSessionResponse>;
