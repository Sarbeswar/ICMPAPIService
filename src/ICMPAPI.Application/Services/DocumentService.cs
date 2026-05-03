using ICMPAPI.Application.DTOs;
using ICMPAPI.Application.Interfaces;
using ICMPAPI.Domain.Interfaces;

namespace ICMPAPI.Application.Services;

public sealed class DocumentService(IRequestIdGenerator requestIdGenerator, IKafkaProducer kafkaProducer) : IDocumentService
{
    public async Task<DocumentUploadResponse> InitiateDocumentUploadAsync(DocumentUploadRequest request, CancellationToken cancellationToken)
    {
        var requestId = requestIdGenerator.Generate();
        var command = new DocumentInitiateCommand
        {
            RequestId = requestId,
            FileName = request.File.FileName,
            ContentType = request.File.ContentType,
            FileSize = request.File.Length,
            RequestedAtUtc = DateTimeOffset.UtcNow
        };

        await kafkaProducer.PublishDocumentInitiateCommandAsync(command, cancellationToken);
        return new DocumentUploadResponse(requestId, "Initiated");
    }
}
