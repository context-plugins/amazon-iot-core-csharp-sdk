namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the GetTopicRule operation.
/// </summary>
public sealed record GetTopicRuleRequest
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    public required string RuleName { get; init; }
}
