namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the EnableTopicRule operation.
/// </summary>
public sealed record EnableTopicRuleRequest
{
    /// <summary>
    /// The name of the topic rule to enable.
    /// </summary>
    public required string RuleName { get; init; }
}
