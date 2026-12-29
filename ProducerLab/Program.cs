using Confluent.Kafka;

var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    Acks = Acks.All,
    EnableIdempotence = true
};

using var producer = new ProducerBuilder<string, string>(config).Build();

var result = await producer.ProduceAsync(
    "kafka-lab",
    new Message<string, string>
    {
        Key = "order-1001",
        Value = "Hello Kafka from C#" 
    });

Console.WriteLine($"Delivered to {result.TopicPartitionOffset}");