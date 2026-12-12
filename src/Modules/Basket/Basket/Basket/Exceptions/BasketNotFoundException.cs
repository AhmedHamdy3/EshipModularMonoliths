using Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Basket.Exceptions
{
    internal class BasketNotFoundException(string userName) 
        : NotFoundException("ShoppingCart", userName)
    {
    }
}
