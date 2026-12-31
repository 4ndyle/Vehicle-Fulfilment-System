using Fulfillment.Shared;

namespace OrderService.Services;

public interface IOrderManagementService
{
    Task<FulfillmentEvent> CreateOrder(string model, int amount, CancellationToken ct);
    Task<FulfillmentEvent> GetOrder(int id);
}

public class OrderManagementService : IOrderManagementService
{
    private readonly KafkaPublisher _publisher;

    public OrderManagementService(KafkaPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task<FulfillmentEvent> CreateOrder(string model, int amount, CancellationToken ct)
    {
        var order = new FulfillmentEvent(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Events.OrderCreated,
            1,
            model,
            amount,
            DateTime.UtcNow,
            null
        );

        await _publisher.PublishAsync(order, ct);

        return order;
    }

    public Task<FulfillmentEvent> GetOrder(int id)
    {
        throw new NotImplementedException();
    }
}
