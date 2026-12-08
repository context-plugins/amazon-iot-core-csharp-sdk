using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Things;

/// <summary>
/// The inputs of the AssociateWirelessGatewayWithThing operation.
/// </summary>
public sealed record AssociateWirelessGatewayWithThingRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessGatewaysThingRequest? Body { get; init; }
}
