namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the DisableTopicRule operation.
/// </summary>
public sealed record DisableTopicRuleRequest
{
    /// <summary>
    /// The name of the rule to disable.
    /// </summary>
    public required string RuleName { get; init; }
}
