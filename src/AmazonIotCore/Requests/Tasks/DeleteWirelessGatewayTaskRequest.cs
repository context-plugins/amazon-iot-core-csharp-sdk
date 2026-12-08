namespace AmazonIotCore.Requests.Tasks;

/// <summary>
/// The inputs of the DeleteWirelessGatewayTask operation.
/// </summary>
public sealed record DeleteWirelessGatewayTaskRequest
{
    /// <summary>
    /// The ID of the resource to delete.
    /// </summary>
    public required string Id { get; init; }
}
