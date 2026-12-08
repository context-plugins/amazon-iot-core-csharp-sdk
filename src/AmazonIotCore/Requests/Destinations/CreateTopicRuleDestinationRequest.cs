using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the CreateTopicRuleDestination operation.
/// </summary>
public sealed record CreateTopicRuleDestinationRequest
{
    public DestinationsRequest? Body { get; init; }
}
