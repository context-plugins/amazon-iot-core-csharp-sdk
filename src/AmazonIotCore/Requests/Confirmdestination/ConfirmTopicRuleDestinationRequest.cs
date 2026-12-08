namespace AmazonIotCore.Requests.Confirmdestination;

/// <summary>
/// The inputs of the ConfirmTopicRuleDestination operation.
/// </summary>
public sealed record ConfirmTopicRuleDestinationRequest
{
    /// <summary>
    /// The token used to confirm ownership or access to the topic rule confirmation URL.
    /// </summary>
    public required string ConfirmationToken { get; init; }
}
