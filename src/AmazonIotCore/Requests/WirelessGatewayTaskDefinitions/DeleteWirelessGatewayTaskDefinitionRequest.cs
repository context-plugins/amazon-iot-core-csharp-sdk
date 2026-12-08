namespace AmazonIotCore.Requests.WirelessGatewayTaskDefinitions;

/// <summary>
/// The inputs of the DeleteWirelessGatewayTaskDefinition operation.
/// </summary>
public sealed record DeleteWirelessGatewayTaskDefinitionRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
