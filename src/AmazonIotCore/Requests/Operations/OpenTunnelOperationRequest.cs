using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the OpenTunnel operation.
/// </summary>
public sealed record OpenTunnelOperationRequest
{
    public required XAmzTargetOpenTunnel XAmzTarget { get; init; }
}
