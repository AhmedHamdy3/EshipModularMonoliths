namespace Catalog.Products.Features.GetProductById
{

    internal class GetProductByIdHandler(CatalogDbContext dbContext) : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == query.Id, cancellationToken);
            if (product == null)
            {
                throw new Exception($"Product not found: {query.Id}");
            }
            var productDto = product.Adapt<ProductDto>();
            return new GetProductByIdResult(productDto);
        }
    }
}
