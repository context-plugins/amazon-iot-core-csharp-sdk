using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DetectMitigationActionsTaskStatistics
{
    /// <summary>
    /// The actions that were performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsExecuted")]
    public int? ActionsExecuted { get; init; }

    /// <summary>
    /// The actions that were skipped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsSkipped")]
    public int? ActionsSkipped { get; init; }

    /// <summary>
    /// The actions that failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsFailed")]
    public int? ActionsFailed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
