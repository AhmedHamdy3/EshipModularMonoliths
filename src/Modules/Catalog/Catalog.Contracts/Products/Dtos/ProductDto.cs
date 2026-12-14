    using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Contracts.Products.Dtos
{
    public record ProductDto(Guid Id, string Name, List<string> Category, string Description, string ImageFile, decimal Price);
}
