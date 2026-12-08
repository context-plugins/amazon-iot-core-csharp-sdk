using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTunnel operation.
/// </summary>
public sealed record DescribeTunnelOperationRequest
{
    public required XAmzTargetDescribeTunnel XAmzTarget { get; init; }
}
