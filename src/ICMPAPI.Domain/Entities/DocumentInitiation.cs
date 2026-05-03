namespace ICMPAPI.Domain.Entities;

public sealed class DocumentInitiation
{
    public required string RequestId { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required long FileSize { get; init; }
    public required DateTimeOffset RequestedAtUtc { get; init; }
}
