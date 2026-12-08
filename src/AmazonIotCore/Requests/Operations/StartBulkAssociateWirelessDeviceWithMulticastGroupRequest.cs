using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the StartBulkAssociateWirelessDeviceWithMulticastGroup operation.
/// </summary>
public sealed record StartBulkAssociateWirelessDeviceWithMulticastGroupRequest
{
    public required string Id { get; init; }

    public MulticastGroupsBulkRequest? Body { get; init; }
}
