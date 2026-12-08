namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the DeleteTopicRule operation.
/// </summary>
public sealed record DeleteTopicRuleRequest
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    public required string RuleName { get; init; }
}
