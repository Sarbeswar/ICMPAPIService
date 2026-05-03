using ICMPAPI.Application.DTOs;

namespace ICMPAPI.Application.Interfaces;

public interface IDocumentService
{
    Task<DocumentUploadResponse> InitiateDocumentUploadAsync(DocumentUploadRequest request, CancellationToken cancellationToken);
}
