using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the ReplaceTopicRule operation.
/// </summary>
public sealed record ReplaceTopicRuleRequest
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    public required string RuleName { get; init; }

    public TopicRulePayload? Body { get; init; }
}
