using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessGateways;

/// <summary>
/// The inputs of the CreateWirelessGateway operation.
/// </summary>
public sealed record CreateWirelessGatewayRequest
{
    public WirelessGatewaysRequest? Body { get; init; }
}
