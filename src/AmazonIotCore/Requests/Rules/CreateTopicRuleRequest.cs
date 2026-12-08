using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Rules;

/// <summary>
/// The inputs of the CreateTopicRule operation.
/// </summary>
public sealed record CreateTopicRuleRequest
{
    /// <summary>
    /// The name of the rule.
    /// </summary>
    public required string RuleName { get; init; }

    /// <summary>
    /// Metadata which can be used to manage the topic rule. For URI Request parameters use format: ...key1=value1&amp;key2=value2... For the CLI command-line parameter use format: --tags "key1=value1&amp;key2=value2..." For the cli-input-json file use format: "tags": "key1=value1&amp;key2=value2..."
    /// </summary>
    public string? XAmzTagging { get; init; }

    public TopicRulePayload? Body { get; init; }
}
