using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.WirelessGatewayTaskDefinitions;

/// <summary>
/// The inputs of the CreateWirelessGatewayTaskDefinition operation.
/// </summary>
public sealed record CreateWirelessGatewayTaskDefinitionRequest
{
    public WirelessGatewayTaskDefinitionsRequest? Body { get; init; }
}
