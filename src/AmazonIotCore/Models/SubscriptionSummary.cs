using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SubscriptionSummary
{
    /// <summary>
    /// The topic filter pattern that the client is subscribed to. May include MQTT wildcards such as + (single-level) and # (multi-level).
    /// </summary>
    [JsonPropertyName("topicFilter")]
    public required string TopicFilter
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Quality of Service (QoS) level for the subscription. Valid values are 0 (at most once) and 1 (at least once).
    /// </summary>
    [JsonPropertyName("qos")]
    public required int Qos { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
