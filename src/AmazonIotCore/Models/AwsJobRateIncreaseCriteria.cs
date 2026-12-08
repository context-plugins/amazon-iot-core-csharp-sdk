using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AwsJobRateIncreaseCriteria
{
    /// <summary>
    /// When this number of things have been notified, it will initiate an increase in the rollout rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfNotifiedThings")]
    public int? NumberOfNotifiedThings { get; init; }

    /// <summary>
    /// When this number of things have succeeded in their job execution, it will initiate an increase in the rollout rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSucceededThings")]
    public int? NumberOfSucceededThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
