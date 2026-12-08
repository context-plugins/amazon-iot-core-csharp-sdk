using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record MachineLearningDetectionConfig
{
    /// <summary>
    /// The sensitivity of anomalous behavior evaluation. Can be Low, Medium, or High.
    /// </summary>
    [JsonPropertyName("confidenceLevel")]
    public required ConfidenceLevel ConfidenceLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
