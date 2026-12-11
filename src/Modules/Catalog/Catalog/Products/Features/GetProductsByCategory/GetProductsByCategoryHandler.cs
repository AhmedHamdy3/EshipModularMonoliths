using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Products.Features.GetProductsByCategory
{
    public record GetProductsByCategoryQuery(string Category) : IQuery<GetProductsByCategoryResult>;
    
    public record GetProductsByCategoryResult(IEnumerable<ProductDto> Products);
    
    internal class GetProductsByCategoryHandler : IQueryHandler<GetProductsByCategoryQuery, GetProductsByCategoryResult>
    {
        private readonly CatalogDbContext dbContext;
        public GetProductsByCategoryHandler(CatalogDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<GetProductsByCategoryResult> Handle(GetProductsByCategoryQuery query, CancellationToken cancellationToken)
        {
            var products = await dbContext.Products.AsNoTracking()
                .Where(p => p.Category.Contains(query.Category))
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);
            var productDtos = products.Adapt<List<ProductDto>>();
            return new GetProductsByCategoryResult(productDtos);
        }   
    }
}
