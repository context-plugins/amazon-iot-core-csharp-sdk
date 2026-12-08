namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the ListTopicRules operation.
/// </summary>
public sealed record ListTopicRulesRequest
{
    /// <summary>
    /// The topic.
    /// </summary>
    public string? Topic { get; init; }

    /// <summary>
    /// The maximum number of results to return.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// To retrieve the next set of results, the nextToken value from a previous response; otherwise null to receive the first set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Specifies whether the rule is disabled.
    /// </summary>
    public bool? RuleDisabled { get; init; }
}
