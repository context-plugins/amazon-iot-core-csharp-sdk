using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the UpdateTopicRuleDestination operation.
/// </summary>
public sealed record UpdateTopicRuleDestinationRequest
{
    public DestinationsRequestUpdateTopicRuleDestination? Body { get; init; }
}
