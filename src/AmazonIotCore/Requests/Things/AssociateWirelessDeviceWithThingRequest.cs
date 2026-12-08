using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the AssociateWirelessDeviceWithThing operation.
/// </summary>
public sealed record AssociateWirelessDeviceWithThingRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessDevicesThingRequest? Body { get; init; }
}
