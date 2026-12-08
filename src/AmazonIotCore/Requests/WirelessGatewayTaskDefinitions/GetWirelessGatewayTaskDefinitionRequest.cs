namespace AmazonIotCore.Requests.WirelessGatewayTaskDefinitions;

/// <summary>
/// The inputs of the GetWirelessGatewayTaskDefinition operation.
/// </summary>
public sealed record GetWirelessGatewayTaskDefinitionRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
