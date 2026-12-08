namespace AmazonIotCore.Requests.Destinations;

/// <summary>
/// The inputs of the DeleteTopicRuleDestination operation.
/// </summary>
public sealed record DeleteTopicRuleDestinationRequest
{
    /// <summary>
    /// The ARN of the topic rule destination to delete.
    /// </summary>
    public required string Arn { get; init; }
}
