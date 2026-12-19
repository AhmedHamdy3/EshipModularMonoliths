using Ordering.Orders.Models;
using Shared.DDD;

namespace Ordering.Orders.Events
{
    public class OrderCreatedEvent(Order Order) : IDomainEvent
    {
    }
}
