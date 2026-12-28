using Confluent.Kafka;

var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    BrokerAddressFamily = BrokerAddressFamily.V4,
    GroupId = args.Length > 0 ? args[0] : "lab-group",
    AutoOffsetReset = AutoOffsetReset.Earliest,
    EnableAutoCommit = false,
    EnableAutoOffsetStore = false
};

using var consumer = new ConsumerBuilder<string, string>(config).Build();
using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

consumer.Subscribe("kafka-lab");
try
{
    while (!cts.IsCancellationRequested)
    {
        var record = consumer.Consume(cts.Token);
        Console.WriteLine(
            $"Key={record.Message.Key}, Value={record.Message.Value}, " +
            $"Position={record.TopicPartitionOffset}");

        // In a real app, finish the business operation before committing.
        consumer.Commit(record);
    }
}
catch (OperationCanceledException) when (cts.IsCancellationRequested)
{
    // Ctrl+C requested a graceful exit.
}
finally
{
    consumer.Close();
}
