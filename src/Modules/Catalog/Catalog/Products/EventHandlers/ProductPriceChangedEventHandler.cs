using MassTransit;
using Shared.Messaging.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Products.EventHandlers
{
    public class ProductPriceChangedEventHandler(IBus bus,ILogger<ProductPriceChangedEventHandler> logger) 
        : INotificationHandler<ProductPriceChangedEvent>
    {
        public async Task Handle(ProductPriceChangedEvent notification, CancellationToken cancellationToken)
        {
            logger.LogInformation("Domain Event Handler: {DomainEvent}", notification.GetType().Name);
            var integrationEvent = new ProductPriceChangedIntegrationEvent
            {
                ProductId = notification.Product.Id,
                Name = notification.Product.Name,
                Category = notification.Product.Category,
                Description = notification.Product.Description,
                ImageFile = notification.Product.ImageFile,
                Price = notification.Product.Price
            };
            await bus.Publish(integrationEvent, cancellationToken);
        }
    }
}
