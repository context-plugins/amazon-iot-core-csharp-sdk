using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the StartBulkDisassociateWirelessDeviceFromMulticastGroup operation.
/// </summary>
public sealed record StartBulkDisassociateWirelessDeviceFromMulticastGroupRequest
{
    public required string Id { get; init; }

    public MulticastGroupsBulkRequest? Body { get; init; }
}
