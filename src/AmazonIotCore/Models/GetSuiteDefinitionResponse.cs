using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GetSuiteDefinitionResponse
{
    /// <summary>
    /// Suite definition ID of the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionId")]
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// The ARN of the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionArn")]
    public string? SuiteDefinitionArn { get; init; }

    /// <summary>
    /// Suite definition version of the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionVersion")]
    public string? SuiteDefinitionVersion { get; init; }

    /// <summary>
    /// Latest suite definition version of the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionConfiguration")]
    public SuiteDefinitionConfiguration? SuiteDefinitionConfiguration { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the suite definition was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the suite definition was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedAt")]
    public DateTimeOffset? LastModifiedAt { get; init; }

    /// <summary>
    /// Tags attached to the suite definition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSuiteDefinitionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuiteDefinitionId.ValueEquals(other.SuiteDefinitionId)
            && SuiteDefinitionArn.ValueEquals(other.SuiteDefinitionArn)
            && SuiteDefinitionVersion.ValueEquals(other.SuiteDefinitionVersion)
            && LatestVersion.ValueEquals(other.LatestVersion)
            && SuiteDefinitionConfiguration.ValueEquals(other.SuiteDefinitionConfiguration)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastModifiedAt.ValueEquals(other.LastModifiedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuiteDefinitionId);
        hash.AddValue(SuiteDefinitionArn);
        hash.AddValue(SuiteDefinitionVersion);
        hash.AddValue(LatestVersion);
        hash.AddValue(SuiteDefinitionConfiguration);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastModifiedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
