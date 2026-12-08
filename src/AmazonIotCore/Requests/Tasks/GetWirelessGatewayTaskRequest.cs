namespace AmazonIotCore.Requests.Tasks;

/// <summary>
/// The inputs of the GetWirelessGatewayTask operation.
/// </summary>
public sealed record GetWirelessGatewayTaskRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
