using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AwsJobAbortConfig
{
    /// <summary>
    /// The list of criteria that determine when and how to abort the job.
    /// </summary>
    [JsonPropertyName("abortCriteriaList")]
    public required IReadOnlyList<AwsJobAbortCriteria> AbortCriteriaList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsJobAbortConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AbortCriteriaList.ValueEquals(other.AbortCriteriaList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AbortCriteriaList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
