using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Pagination
{
    public record PaginatedRequest(int PageIndex, int PageSize);
    
}
