using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Ordering.Data;
using Ordering.Orders.Dtos;
using Ordering.Orders.Features.CreateOrder;
using Shared.Messaging.Events;

namespace Ordering.Orders.Events
{
    public class BasketCheckoutIntegrationEventHandler
        (ISender sender, OrderingDbContext dbContext, ILogger<BasketCheckoutIntegrationEventHandler> logger)
        : IConsumer<BasketCheckoutIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutIntegrationEvent> context)
        {
            var messageId = context.Message.EventId;
            if (messageId == Guid.Empty)
            {
                throw new InvalidOperationException("Basket checkout events must have a non-empty EventId.");
            }

            const string consumer = nameof(BasketCheckoutIntegrationEventHandler);
            var cancellationToken = context.CancellationToken;
            var alreadyProcessed = await dbContext.InboxMessages.AnyAsync(
                message => message.MessageId == messageId && message.Consumer == consumer,
                cancellationToken);

            if (alreadyProcessed)
            {
                logger.LogInformation("Skipping already processed checkout event {EventId}", messageId);
                return;
            }

            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var inboxMessage = new InboxMessage
                {
                    MessageId = messageId,
                    Consumer = consumer,
                    ProcessedOn = DateTime.UtcNow
                };
                dbContext.InboxMessages.Add(inboxMessage);
                await dbContext.SaveChangesAsync(cancellationToken);
                var createOrderCommand = MapToCreateOrderCommand(context.Message);
                await sender.Send(createOrderCommand, cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                logger.LogInformation("Processed checkout event {EventId}", messageId);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
            }
        }
        private CreateOrderCommand MapToCreateOrderCommand(BasketCheckoutIntegrationEvent message)
        {
            var addressDto = new AddressDto(message.FirstName, message.LastName, message.EmailAddress, message.AddressLine, message.Country, message.State, message.ZipCode);
            var paymentDto = new PaymentDto(message.CardName, message.CardNumber, message.Expiration, message.Cvv, message.PaymentMethod);
            var orderId = Guid.NewGuid();

            var orderDto = new OrderDto(
                Id: orderId,
                CustomerId: message.CustomerId,
                OrderName: message.UserName,
                ShippingAddress: addressDto,
                BillingAddress: addressDto,
                Payment: paymentDto,
                Items:
                [
                    new OrderItemDto(orderId, new Guid("5334c996-8457-4cf0-815c-ed2b77c4ff61"), 2, 500),
                    new OrderItemDto(orderId, new Guid("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"), 1, 400)
                ]);

            return new CreateOrderCommand(orderDto);
        }
    }
}
