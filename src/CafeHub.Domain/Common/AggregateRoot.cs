namespace CafeHub.Domain.Common;

/// <summary>
/// Marker for aggregate roots. An aggregate root is the transaction boundary;
/// other aggregates are referenced by id, never by object navigation.
/// </summary>
public abstract class AggregateRoot : Entity
{
    protected AggregateRoot()
    {
    }

    protected AggregateRoot(Guid id)
        : base(id)
    {
    }
}
