using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AuditCheckDetails
{
    /// <summary>
    /// The completion status of this check. One of "IN_PROGRESS", "WAITING_FOR_DATA_COLLECTION", "CANCELED", "COMPLETED_COMPLIANT", "COMPLETED_NON_COMPLIANT", or "FAILED".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkRunStatus")]
    public CheckRunStatus? CheckRunStatus { get; init; }

    /// <summary>
    /// True if the check is complete and found all resources compliant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkCompliant")]
    public bool? CheckCompliant { get; init; }

    /// <summary>
    /// The number of resources on which the check was performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResourcesCount")]
    public int? TotalResourcesCount { get; init; }

    /// <summary>
    /// The number of resources that were found noncompliant during the check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonCompliantResourcesCount")]
    public int? NonCompliantResourcesCount { get; init; }

    /// <summary>
    /// Describes how many of the non-compliant resources created during the evaluation of an audit check were marked as suppressed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressedNonCompliantResourcesCount")]
    public int? SuppressedNonCompliantResourcesCount { get; init; }

    /// <summary>
    /// The code of any error encountered when this check is performed during this audit. One of "INSUFFICIENT_PERMISSIONS" or "AUDIT_CHECK_DISABLED".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// The message associated with any error encountered when this check is performed during this audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
