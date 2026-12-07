using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DDD
{
    public interface IAggregate<T> : IEntity<T>, IAggregate
    {
    }
    public interface IAggregate : IEntity
    {
        IReadOnlyList<IDomainEvent> DomainEvents { get; }
        IDomainEvent[] ClearDomainEvents();
    }
}
