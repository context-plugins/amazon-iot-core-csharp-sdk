using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DescribeAuditMitigationActionsTaskResponse
{
    /// <summary>
    /// The current status of the task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatus")]
    public TaskStatusDescribeAuditMitigationActionsTaskResponse? TaskStatus { get; init; }

    /// <summary>
    /// The date and time when the task was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time when the task was completed or canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Aggregate counts of the results when the mitigation tasks were applied to the findings for this audit mitigation actions task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStatistics")]
    public IReadOnlyDictionary<string, TaskStatisticsForAuditCheck>? TaskStatistics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public AuditMitigationActionsTaskTarget? Target { get; init; }

    /// <summary>
    /// Specifies the mitigation actions that should be applied to specific audit checks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckToActionsMapping")]
    public IReadOnlyDictionary<string, JsonElement>? AuditCheckToActionsMapping
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Specifies the mitigation actions and their parameters that are applied as part of this task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionsDefinition")]
    public IReadOnlyList<MitigationAction>? ActionsDefinition { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAuditMitigationActionsTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskStatus.ValueEquals(other.TaskStatus)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && TaskStatistics.ValueEquals(other.TaskStatistics)
            && Target.ValueEquals(other.Target)
            && AuditCheckToActionsMapping.ValueEquals(other.AuditCheckToActionsMapping)
            && ActionsDefinition.ValueEquals(other.ActionsDefinition)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskStatus);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(TaskStatistics);
        hash.AddValue(Target);
        hash.AddValue(AuditCheckToActionsMapping);
        hash.AddValue(ActionsDefinition);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
