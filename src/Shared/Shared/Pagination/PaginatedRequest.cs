using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Pagination
{
    public record PaginationRequest(int PageIndex, int PageSize);
    
}
