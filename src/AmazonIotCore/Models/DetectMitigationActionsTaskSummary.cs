using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DetectMitigationActionsTaskSummary
{
    /// <summary>
    /// The unique identifier of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    public string? TaskId { get; init; }

    /// <summary>
    /// The status of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public TaskStatusAwsIoTDetectApi? TaskStatus { get; init; }

    /// <summary>
    /// The date the task started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    /// <summary>
    /// The date the task ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskEndTime")]
    public DateTimeOffset? TaskEndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public DetectMitigationActionsTaskTarget? Target { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("violationEventOccurrenceRange")]
    public ViolationEventOccurrenceRange? ViolationEventOccurrenceRange { get; init; }

    /// <summary>
    /// Includes only active violations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlyActiveViolationsIncluded")]
    public bool? OnlyActiveViolationsIncluded { get; init; }

    /// <summary>
    /// Includes suppressed alerts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressedAlertsIncluded")]
    public bool? SuppressedAlertsIncluded { get; init; }

    /// <summary>
    /// The definition of the actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsDefinition")]
    public IReadOnlyList<MitigationAction>? ActionsDefinition { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public DetectMitigationActionsTaskStatistics? TaskStatistics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectMitigationActionsTaskSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskId.ValueEquals(other.TaskId)
            && TaskStatus.ValueEquals(other.TaskStatus)
            && TaskStartTime.ValueEquals(other.TaskStartTime)
            && TaskEndTime.ValueEquals(other.TaskEndTime)
            && Target.ValueEquals(other.Target)
            && ViolationEventOccurrenceRange.ValueEquals(other.ViolationEventOccurrenceRange)
            && OnlyActiveViolationsIncluded.ValueEquals(other.OnlyActiveViolationsIncluded)
            && SuppressedAlertsIncluded.ValueEquals(other.SuppressedAlertsIncluded)
            && ActionsDefinition.ValueEquals(other.ActionsDefinition)
            && TaskStatistics.ValueEquals(other.TaskStatistics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskId);
        hash.AddValue(TaskStatus);
        hash.AddValue(TaskStartTime);
        hash.AddValue(TaskEndTime);
        hash.AddValue(Target);
        hash.AddValue(ViolationEventOccurrenceRange);
        hash.AddValue(OnlyActiveViolationsIncluded);
        hash.AddValue(SuppressedAlertsIncluded);
        hash.AddValue(ActionsDefinition);
        hash.AddValue(TaskStatistics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
