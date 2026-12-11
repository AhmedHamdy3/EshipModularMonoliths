
using FluentValidation;

namespace Catalog.Products.Features.CreateProduct
{
    public record CreateProductCommand(ProductDto Product) 
        : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);
    internal class CreateProductHandler(CatalogDbContext dbContext)
        : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            var product = CreateNewProduct(command.Product);

            dbContext.Products.Add(product);
            dbContext.SaveChanges();

            return new CreateProductResult(product.Id);
        }

        private Product CreateNewProduct(ProductDto productDto)
        {
            var product = Product.Create(
                    new Guid(),
                    productDto.Name,
                    productDto.Category,
                    productDto.Description,
                    productDto.ImageFile,
                    productDto.Price);
            return product;
        }
    }
}
