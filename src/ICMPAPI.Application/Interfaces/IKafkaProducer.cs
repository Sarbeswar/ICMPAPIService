using ICMPAPI.Application.DTOs;

namespace ICMPAPI.Application.Interfaces;

public interface IKafkaProducer
{
    Task PublishDocumentInitiateCommandAsync(DocumentInitiateCommand command, CancellationToken cancellationToken);
}
