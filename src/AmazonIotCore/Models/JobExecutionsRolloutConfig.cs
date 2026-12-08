using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record JobExecutionsRolloutConfig
{
    /// <summary>
    /// The maximum number of things that will be notified of a pending job, per minute. This parameter allows you to create a staged rollout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumPerMinute")]
    public int? MaximumPerMinute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exponentialRate")]
    public ExponentialRolloutRate? ExponentialRate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
