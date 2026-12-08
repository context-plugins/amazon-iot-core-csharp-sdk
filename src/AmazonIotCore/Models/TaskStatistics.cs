using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TaskStatistics
{
    /// <summary>
    /// The number of checks in this audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalChecks")]
    public int? TotalChecks { get; init; }

    /// <summary>
    /// The number of checks in progress.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inProgressChecks")]
    public int? InProgressChecks { get; init; }

    /// <summary>
    /// The number of checks waiting for data collection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("waitingForDataCollectionChecks")]
    public int? WaitingForDataCollectionChecks { get; init; }

    /// <summary>
    /// The number of checks that found compliant resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compliantChecks")]
    public int? CompliantChecks { get; init; }

    /// <summary>
    /// The number of checks that found noncompliant resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonCompliantChecks")]
    public int? NonCompliantChecks { get; init; }

    /// <summary>
    /// The number of checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedChecks")]
    public int? FailedChecks { get; init; }

    /// <summary>
    /// The number of checks that did not run because the audit was canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceledChecks")]
    public int? CanceledChecks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
