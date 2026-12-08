using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Tasks;

/// <summary>
/// The inputs of the CreateWirelessGatewayTask operation.
/// </summary>
public sealed record CreateWirelessGatewayTaskRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessGatewaysTasksRequest? Body { get; init; }
}
