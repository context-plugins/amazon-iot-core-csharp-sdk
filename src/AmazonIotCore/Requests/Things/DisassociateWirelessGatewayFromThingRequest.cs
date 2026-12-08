namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the DisassociateWirelessGatewayFromThing operation.
/// </summary>
public sealed record DisassociateWirelessGatewayFromThingRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }
}
