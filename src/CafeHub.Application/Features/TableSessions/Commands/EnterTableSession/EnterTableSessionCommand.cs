using CafeHub.Application.Common.Messaging;

namespace CafeHub.Application.Features.TableSessions.Commands.EnterTableSession;

/// <summary>
/// Opens a new table session or joins the existing open session for the scanned table code.
/// The response carries the opaque token the guest must send as <c>X-Table-Session-Token</c>.
/// </summary>
public sealed record EnterTableSessionCommand(string TableCode) : ICommand<EnterTableSessionResponse>;
