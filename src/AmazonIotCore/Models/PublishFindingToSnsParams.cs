using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record PublishFindingToSnsParams
{
    /// <summary>
    /// The ARN of the topic to which you want to publish the findings.
    /// </summary>
    [JsonPropertyName("topicArn")]
    public required string TopicArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
