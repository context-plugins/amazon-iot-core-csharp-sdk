using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.WirelessGateways;

/// <summary>
/// The inputs of the GetWirelessGateway operation.
/// </summary>
public sealed record GetWirelessGatewayRequest
{
    /// <summary>
    /// The identifier of the wireless gateway to get.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The type of identifier used in identifier.
    /// </summary>
    public required IdentifierTypeAwsIoTWirelessGatewaysApi IdentifierType { get; init; }
}
