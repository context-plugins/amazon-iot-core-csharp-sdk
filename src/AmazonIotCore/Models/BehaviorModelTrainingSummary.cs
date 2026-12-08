using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record BehaviorModelTrainingSummary
{
    /// <summary>
    /// The name of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The name of the behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behaviorName")]
    public string? BehaviorName { get; init; }

    /// <summary>
    /// The date a training model started collecting data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trainingDataCollectionStartDate")]
    public DateTimeOffset? TrainingDataCollectionStartDate { get; init; }

    /// <summary>
    /// The status of the behavior model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelStatus")]
    public ModelStatus? ModelStatus { get; init; }

    /// <summary>
    /// The percentage of datapoints collected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datapointsCollectionPercentage")]
    public double? DatapointsCollectionPercentage { get; init; }

    /// <summary>
    /// The date the model was last refreshed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModelRefreshDate")]
    public DateTimeOffset? LastModelRefreshDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
