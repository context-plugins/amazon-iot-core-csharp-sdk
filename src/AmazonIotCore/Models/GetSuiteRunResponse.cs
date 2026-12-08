using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetSuiteRunResponse
{
    /// <summary>
    /// Suite definition ID for the test suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionId")]
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite definition version for the test suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionVersion")]
    public string? SuiteDefinitionVersion { get; init; }

    /// <summary>
    /// Suite run ID for the test suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteRunId")]
    public string? SuiteRunId { get; init; }

    /// <summary>
    /// The ARN of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteRunArn")]
    public string? SuiteRunArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteRunConfiguration")]
    public SuiteRunConfiguration? SuiteRunConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("testResult")]
    public TestResult? TestResult { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the test suite run started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the test suite run ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Status for the test suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusGetSuiteRunResponse? Status { get; init; }

    /// <summary>
    /// Error reason for any test suite run failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorReason")]
    public string? ErrorReason { get; init; }

    /// <summary>
    /// The tags attached to the suite run.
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

    public virtual bool Equals(GetSuiteRunResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuiteDefinitionId.ValueEquals(other.SuiteDefinitionId)
            && SuiteDefinitionVersion.ValueEquals(other.SuiteDefinitionVersion)
            && SuiteRunId.ValueEquals(other.SuiteRunId)
            && SuiteRunArn.ValueEquals(other.SuiteRunArn)
            && SuiteRunConfiguration.ValueEquals(other.SuiteRunConfiguration)
            && TestResult.ValueEquals(other.TestResult)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Status.ValueEquals(other.Status)
            && ErrorReason.ValueEquals(other.ErrorReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuiteDefinitionId);
        hash.AddValue(SuiteDefinitionVersion);
        hash.AddValue(SuiteRunId);
        hash.AddValue(SuiteRunArn);
        hash.AddValue(SuiteRunConfiguration);
        hash.AddValue(TestResult);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Status);
        hash.AddValue(ErrorReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
