using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Exceptions
{
    public class InternalServerException : Exception
    {
        public string? Details { get;}
        public InternalServerException(string message) : base(message)
        {
            
        }
        public InternalServerException(string messasge, string details) : base(messasge)
        {
            Details = details;
        }
    }
}
