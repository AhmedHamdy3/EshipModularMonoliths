using Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Orders.Exceptions
{
    public class OrderNotFoundException(Guid orderId)
         : NotFoundException("Order", orderId)
    {
    }
}
