namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the GetTopicRuleDestination operation.
/// </summary>
public sealed record GetTopicRuleDestinationRequest
{
    /// <summary>
    /// The ARN of the topic rule destination.
    /// </summary>
    public required string Arn { get; init; }
}
