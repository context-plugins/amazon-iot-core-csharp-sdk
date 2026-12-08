namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetWirelessGatewayFirmwareInformation operation.
/// </summary>
public sealed record GetWirelessGatewayFirmwareInformationRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
