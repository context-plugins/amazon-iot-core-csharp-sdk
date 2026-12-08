using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the CloseTunnel operation.
/// </summary>
public sealed record CloseTunnelOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
