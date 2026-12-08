using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessGateways;

/// <summary>
/// The inputs of the UpdateWirelessGateway operation.
/// </summary>
public sealed record UpdateWirelessGatewayRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessGatewaysRequestUpdateWirelessGateway? Body { get; init; }
}
