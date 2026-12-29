using Confluent.Kafka;
using System.Text.Json;

namespace Fulfillment.Shared;

public sealed class KafkaSubscriber(string bootstrapServers)
{
    public async Task RunAsync(
        string groupId, 
        IEnumerable<string> topics, 
        Func<FulfillmentEvent, CancellationToken, Task> handle, 
        CancellationToken ct)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            BrokerAddressFamily = BrokerAddressFamily.V4,
            AllowAutoCreateTopics = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(topics);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var record = consumer.Consume(ct);
                var evt = JsonSerializer.Deserialize<FulfillmentEvent>(record.Message.Value)
                    ?? throw new InvalidOperationException("Failed to deserialize fulfillment event");

                // Minimal checks; later add full contract validation.
                if (evt.Version != 1 ||
                    evt.EventId == Guid.Empty ||
                    evt.OrderId == Guid.Empty ||
                    record.Message.Key != evt.OrderId.ToString() ||
                    record.Topic != Events.Topic(evt.Type))
                {
                    throw new InvalidDataException("Invalid event contract");
                }

                Console.WriteLine($"[{groupId}] received {evt.Type} " +
                    $"order={evt.OrderId} at {record.TopicPartitionOffset}");

                await handle(evt, ct);
                consumer.Commit(record);
            }
        }
        catch(OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Ctrl+C requested a graceful exit.
        }
        finally
        {
            consumer.Close();
        }
    }
}
