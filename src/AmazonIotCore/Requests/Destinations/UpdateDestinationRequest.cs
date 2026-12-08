using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the UpdateDestination operation.
/// </summary>
public sealed record UpdateDestinationRequest
{
    /// <summary>
    /// The new name of the resource.
    /// </summary>
    public required string Name { get; init; }

    public DestinationsRequestUpdateDestination? Body { get; init; }
}
