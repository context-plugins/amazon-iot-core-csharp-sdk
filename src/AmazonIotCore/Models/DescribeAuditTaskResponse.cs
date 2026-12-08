using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DescribeAuditTaskResponse
{
    /// <summary>
    /// The status of the audit: one of "IN_PROGRESS", "COMPLETED", "FAILED", or "CANCELED".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public TaskStatusDescribeAuditTaskResponse? TaskStatus { get; init; }

    /// <summary>
    /// The type of audit: "ON_DEMAND_AUDIT_TASK" or "SCHEDULED_AUDIT_TASK".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskType")]
    public TaskTypeDescribeAuditTaskResponse? TaskType { get; init; }

    /// <summary>
    /// The time the audit started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public TaskStatistics? TaskStatistics { get; init; }

    /// <summary>
    /// The name of the scheduled audit (only if the audit was a scheduled audit).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAuditName")]
    public string? ScheduledAuditName { get; init; }

    /// <summary>
    /// Detailed information about each check performed during this audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditDetails")]
    public IReadOnlyDictionary<string, AuditCheckDetails>? AuditDetails
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAuditTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskStatus.ValueEquals(other.TaskStatus)
            && TaskType.ValueEquals(other.TaskType)
            && TaskStartTime.ValueEquals(other.TaskStartTime)
            && TaskStatistics.ValueEquals(other.TaskStatistics)
            && ScheduledAuditName.ValueEquals(other.ScheduledAuditName)
            && AuditDetails.ValueEquals(other.AuditDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskStatus);
        hash.AddValue(TaskType);
        hash.AddValue(TaskStartTime);
        hash.AddValue(TaskStatistics);
        hash.AddValue(ScheduledAuditName);
        hash.AddValue(AuditDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
