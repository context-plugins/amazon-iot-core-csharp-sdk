using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MetricValue
{
    /// <summary>
    /// If the comparisonOperator calls for a numeric value, use this to specify that numeric value to be compared with the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// If the comparisonOperator calls for a set of CIDRs, use this to specify that set to be compared with the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrs")]
    public IReadOnlyList<string>? Cidrs { get; init; }

    /// <summary>
    /// If the comparisonOperator calls for a set of ports, use this to specify that set to be compared with the metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ports")]
    public IReadOnlyList<int>? Ports { get; init; }

    /// <summary>
    /// The numeral value of a metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public double? Number { get; init; }

    /// <summary>
    /// The numeral values of a metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numbers")]
    public IReadOnlyList<double>? Numbers { get; init; }

    /// <summary>
    /// The string values of a metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strings")]
    public IReadOnlyList<string>? Strings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && Cidrs.ValueEquals(other.Cidrs)
            && Ports.ValueEquals(other.Ports)
            && Number.ValueEquals(other.Number)
            && Numbers.ValueEquals(other.Numbers)
            && Strings.ValueEquals(other.Strings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(Cidrs);
        hash.AddValue(Ports);
        hash.AddValue(Number);
        hash.AddValue(Numbers);
        hash.AddValue(Strings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
