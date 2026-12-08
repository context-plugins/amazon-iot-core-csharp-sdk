using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GetMetricsResponse
{
    /// <summary>
    /// The list of summary metrics that were retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SummaryMetricQueryResults")]
    public IReadOnlyList<SummaryMetricQueryResult>? SummaryMetricQueryResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMetricsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SummaryMetricQueryResults.ValueEquals(other.SummaryMetricQueryResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SummaryMetricQueryResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
