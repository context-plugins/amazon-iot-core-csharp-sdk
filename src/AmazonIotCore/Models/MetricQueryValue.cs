using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MetricQueryValue
{
    /// <summary>
    /// The minimum of the values of all data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Min")]
    public double? Min { get; init; }

    /// <summary>
    /// The maximum of the values of all the data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Max")]
    public double? Max { get; init; }

    /// <summary>
    /// The sum of the values of all data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sum")]
    public double? Sum { get; init; }

    /// <summary>
    /// The average of the values of all data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Avg")]
    public double? Avg { get; init; }

    /// <summary>
    /// The standard deviation of the values of all data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Std")]
    public double? Std { get; init; }

    /// <summary>
    /// The 90th percentile of the values of all data points collected during the aggregation period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("P90")]
    public double? P90 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
