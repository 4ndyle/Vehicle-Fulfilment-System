using Confluent.Kafka;
using System.Text.Json;

namespace Fulfillment.Shared;

public sealed class KafkaPublisher : IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaPublisher(string bootstrapServers)
    {
        _producer = new ProducerBuilder<string, string>(
            new ProducerConfig
            {
                BootstrapServers = bootstrapServers,
                Acks = Acks.All,
                EnableIdempotence = true,
                BrokerAddressFamily = BrokerAddressFamily.V4,
                MessageTimeoutMs = 10000
            }).Build();
    }

    public async Task PublishAsync(FulfillmentEvent evt, CancellationToken ct) {
        var result = await _producer.ProduceAsync(
            Events.Topic(evt.Type),
            new Message<string, string>
            {
                Key = evt.OrderId.ToString(),
                Value = JsonSerializer.Serialize(evt, Events.Json)
            },
            ct);
            
        Console.WriteLine($"Published {evt.Type} for OrderId={evt.OrderId} to offset {result.TopicPartitionOffset}");
    }

    public void Dispose()
    {
        _producer.Flush(TimeSpan.FromSeconds(5));
        _producer.Dispose();
    }
}
