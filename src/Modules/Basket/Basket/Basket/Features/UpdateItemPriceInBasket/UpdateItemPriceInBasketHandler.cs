using Microsoft.AspNetCore.Http.Features;
using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Basket.Features.UpdateItemPriceInBasket
{
    public record UpdateItemPriceInBasketCommand(Guid ProductId, decimal Price) 
        : ICommand<UpdateItemPriceInBasketResult>;
    public record UpdateItemPriceInBasketResult(bool IsSuccess);
    public class UpdateItemPriceInBasketHandler(BasketDbContext dbContext) :
        ICommandHandler<UpdateItemPriceInBasketCommand, UpdateItemPriceInBasketResult>
    {
        public async Task<UpdateItemPriceInBasketResult> Handle(UpdateItemPriceInBasketCommand command, CancellationToken cancellationToken)
        {
            var itemsToUpdate = await dbContext.ShoppingCartItems.Where(i => i.ProductId == command.ProductId)
                    .ToListAsync(cancellationToken);
            if (!itemsToUpdate.Any())
                return new UpdateItemPriceInBasketResult(false);

            foreach(var item in itemsToUpdate)
            {
                item.UpdatePrice(command.Price);
            }
            await dbContext.SaveChangesAsync(cancellationToken);
            return new UpdateItemPriceInBasketResult(true);
        }
    }
}
