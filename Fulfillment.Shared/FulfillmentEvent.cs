using System.Text.Json;
using System.Text.Json.Nodes;

namespace Fulfillment.Shared;

public sealed record FulfillmentEvent(
    Guid EventId,
    Guid OrderId,
    string Type,
    int Version,
    string Model,
    decimal Amount,
    DateTimeOffset OccuredAt,
    Guid? CausationId);

public static class Events
{
    public const string OrderCreated = "OrderCreated";
    public const string PaymentCompleted = "PaymentCompleted";
    public const string InvoiceGenerated = "InvoiceGenerated";
    public const string DeliveryScheduled = "DeliveryScheduled";

    public static readonly JsonSerializerOptions Json = new JsonSerializerOptions(JsonSerializerDefaults.Web);

    public static string Topic(string type)
    {
        switch (type)
        {
            case OrderCreated:
                return "order-created.v1";
            case PaymentCompleted:
                return "payment-completed.v1";
            case InvoiceGenerated:
                return "invoice-generated.v1";
            case DeliveryScheduled:
                return "delivery-scheduled.v1";
        }

        throw new Exception("Unknown event type");
    }

    public static string[] AllTopics => (
        [Topic(OrderCreated), Topic(PaymentCompleted), Topic(InvoiceGenerated), Topic(DeliveryScheduled)]
    );

    public static int Rank(string type)
    {
        switch (type)
        {
            case OrderCreated:
                return 0;
            case PaymentCompleted:
                return 1;
            case InvoiceGenerated:
                return 2;
            case DeliveryScheduled:
                return 3;
        }
        throw new Exception("Unknown event type");  
    }
   
}





