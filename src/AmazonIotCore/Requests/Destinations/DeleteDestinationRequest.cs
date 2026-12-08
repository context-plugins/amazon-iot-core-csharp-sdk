namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the DeleteDestination operation.
/// </summary>
public sealed record DeleteDestinationRequest
{
    /// <summary>
    /// The name of the resource to delete.
    /// </summary>
    public required string Name { get; init; }
}
