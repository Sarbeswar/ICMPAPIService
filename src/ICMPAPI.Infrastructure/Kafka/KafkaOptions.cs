namespace ICMPAPI.Infrastructure.Kafka;

public sealed class KafkaOptions
{
    public const string SectionName = "Kafka";
    public required string BootstrapServers { get; init; }
}
