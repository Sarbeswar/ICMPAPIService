using ICMPAPI.Domain.Interfaces;

namespace ICMPAPI.Infrastructure;

public sealed class RequestIdGenerator : IRequestIdGenerator
{
    public string Generate() => $"ICMP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}";
}
