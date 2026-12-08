namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DisassociateWirelessDeviceFromThing operation.
/// </summary>
public sealed record DisassociateWirelessDeviceFromThingRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }
}
