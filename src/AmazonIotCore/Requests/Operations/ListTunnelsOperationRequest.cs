using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the ListTunnels operation.
/// </summary>
public sealed record ListTunnelsOperationRequest
{
    public required XAmzTargetListTunnels XAmzTarget { get; init; }
}
