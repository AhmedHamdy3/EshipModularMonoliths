using System;
using System.Collections.Generic;
using System.Text;

namespace Basket.Basket.Features.DeleteBasket
{
    public record DeleteBasketResponse(bool IsSuccess);
    internal class DeleteBasketEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/basket/{userName}", async (string userName, ISender sender) =>
            {
                var result = await sender.Send(new DeleteBasketCommand(userName));
                var response = result.Adapt<DeleteBasketResponse>();
                return Results.Ok(response);
            })
                .Produces<DeleteBasketResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .WithName("DeleteBasket")
                .WithDescription("Deletes the shopping cart for the specified user.")
                .WithSummary("Deletes the shopping cart for the specified user.")
                .RequireAuthorization();
        }
    }
}
