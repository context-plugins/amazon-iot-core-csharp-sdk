namespace AmazonIotCore.Requests.WirelessGateways;

/// <summary>
/// The inputs of the DeleteWirelessGateway operation.
/// </summary>
public sealed record DeleteWirelessGatewayRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
