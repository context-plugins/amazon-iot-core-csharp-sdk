using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record Accuracy
{
    /// <summary>
    /// The horizontal accuracy of the estimated position, which is the difference between the estimated location and the actual device location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HorizontalAccuracy")]
    public double? HorizontalAccuracy { get; init; }

    /// <summary>
    /// The vertical accuracy of the estimated position, which is the difference between the estimated altitude and actual device latitude in meters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerticalAccuracy")]
    public double? VerticalAccuracy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
