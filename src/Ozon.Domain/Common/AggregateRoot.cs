namespace Ozon.Domain.Common;

public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull, IStronglyTypedId<TId>
{
    protected AggregateRoot(TId id) : base(id)
    {
    }
}