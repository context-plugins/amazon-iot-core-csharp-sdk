using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record RateIncreaseCriteria
{
    /// <summary>
    /// The threshold for number of notified things that will initiate the increase in rate of rollout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfNotifiedThings")]
    public int? NumberOfNotifiedThings { get; init; }

    /// <summary>
    /// The threshold for number of succeeded things that will initiate the increase in rate of rollout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfSucceededThings")]
    public int? NumberOfSucceededThings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
