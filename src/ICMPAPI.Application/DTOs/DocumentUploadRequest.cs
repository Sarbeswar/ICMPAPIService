using Microsoft.AspNetCore.Http;

namespace ICMPAPI.Application.DTOs;

public sealed class DocumentUploadRequest
{
    public required IFormFile File { get; init; }
}
