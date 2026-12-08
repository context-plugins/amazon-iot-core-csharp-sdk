using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the RotateTunnelAccessToken operation.
/// </summary>
public sealed record RotateTunnelAccessTokenOperationRequest
{
    public required XAmzTargetRotateTunnelAccessToken XAmzTarget { get; init; }
}
