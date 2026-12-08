namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the GetDestination operation.
/// </summary>
public sealed record GetDestinationRequest
{
    /// <summary>
    /// The name of the resource to get.
    /// </summary>
    public required string Name { get; init; }
}
