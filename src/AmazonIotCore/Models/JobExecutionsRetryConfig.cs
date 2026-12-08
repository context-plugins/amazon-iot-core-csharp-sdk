using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record JobExecutionsRetryConfig
{
    /// <summary>
    /// The list of criteria that determines how many retries are allowed for each failure type for a job.
    /// </summary>
    [JsonPropertyName("criteriaList")]
    public required IReadOnlyList<RetryCriteria> CriteriaList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobExecutionsRetryConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CriteriaList.ValueEquals(other.CriteriaList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CriteriaList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
