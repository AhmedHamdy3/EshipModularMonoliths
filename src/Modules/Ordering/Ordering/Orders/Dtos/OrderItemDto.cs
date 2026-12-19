using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Orders.Dtos
{
    public record OrderItemDto(Guid OrderId, Guid ProductId, int Quantity, decimal Price);

}
