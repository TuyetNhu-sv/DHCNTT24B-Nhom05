using MediatR;

namespace CafeHub.Application.Common.Messaging;

/// <summary>Marker shared by every command so the transaction behavior can detect them.</summary>
public interface ICommandBase
{
}

/// <summary>A command that changes state and returns only success or a business error.</summary>
public interface ICommand : IRequest<Models.Result>, ICommandBase
{
}

/// <summary>A command that changes state and returns a response.</summary>
public interface ICommand<out TResponse> : IRequest<TResponse>, ICommandBase
{
}

/// <summary>A read-only request. Queries must not change state.</summary>
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
