using System.Text.Json;
using Confluent.Kafka;
using ICMPAPI.Application.DTOs;
using ICMPAPI.Application.Interfaces;

namespace ICMPAPI.Infrastructure.Kafka;

public sealed class KafkaProducer(IProducer<string, string> producer) : IKafkaProducer
{
    private const string Topic = "doc.initiate.cmd";

    public async Task PublishDocumentInitiateCommandAsync(DocumentInitiateCommand command, CancellationToken cancellationToken)
    {
        var message = new Message<string, string>
        {
            Key = command.RequestId,
            Value = JsonSerializer.Serialize(command)
        };

        await producer.ProduceAsync(Topic, message, cancellationToken);
    }
}
