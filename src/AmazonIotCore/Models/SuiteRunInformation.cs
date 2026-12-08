using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SuiteRunInformation
{
    /// <summary>
    /// Suite definition ID of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionId")]
    public string? SuiteDefinitionId { get; init; }

    /// <summary>
    /// Suite definition version of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionVersion")]
    public string? SuiteDefinitionVersion { get; init; }

    /// <summary>
    /// Suite definition name of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteDefinitionName")]
    public string? SuiteDefinitionName { get; init; }

    /// <summary>
    /// Suite run ID of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suiteRunId")]
    public string? SuiteRunId { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the suite run was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the suite run was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// Date (in Unix epoch time) when the suite run ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endAt")]
    public DateTimeOffset? EndAt { get; init; }

    /// <summary>
    /// Status of the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSuiteRunInformation? Status { get; init; }

    /// <summary>
    /// Number of test cases that passed in the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("passed")]
    public int? Passed { get; init; }

    /// <summary>
    /// Number of test cases that failed in the suite run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    public int? Failed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
