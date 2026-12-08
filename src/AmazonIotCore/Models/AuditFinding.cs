using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record AuditFinding
{
    /// <summary>
    /// A unique identifier for this set of audit findings. This identifier is used to apply mitigation tasks to one or more sets of findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingId")]
    public string? FindingId { get; init; }

    /// <summary>
    /// The ID of the audit that generated this result (finding).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskId")]
    public string? TaskId { get; init; }

    /// <summary>
    /// The audit check that generated this result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkName")]
    public string? CheckName { get; init; }

    /// <summary>
    /// The time the audit started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskStartTime")]
    public DateTimeOffset? TaskStartTime { get; init; }

    /// <summary>
    /// The time the result (finding) was discovered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingTime")]
    public DateTimeOffset? FindingTime { get; init; }

    /// <summary>
    /// The severity of the result (finding).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severity")]
    public Severity? Severity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonCompliantResource")]
    public NonCompliantResource? NonCompliantResource { get; init; }

    /// <summary>
    /// The list of related resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedResources")]
    public IReadOnlyList<RelatedResource>? RelatedResources { get; init; }

    /// <summary>
    /// The reason the resource was noncompliant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonForNonCompliance")]
    public string? ReasonForNonCompliance { get; init; }

    /// <summary>
    /// A code that indicates the reason that the resource was noncompliant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasonForNonComplianceCode")]
    public string? ReasonForNonComplianceCode { get; init; }

    /// <summary>
    /// Indicates whether the audit finding was suppressed or not during reporting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSuppressed")]
    public bool? IsSuppressed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingId.ValueEquals(other.FindingId)
            && TaskId.ValueEquals(other.TaskId)
            && CheckName.ValueEquals(other.CheckName)
            && TaskStartTime.ValueEquals(other.TaskStartTime)
            && FindingTime.ValueEquals(other.FindingTime)
            && Severity.ValueEquals(other.Severity)
            && NonCompliantResource.ValueEquals(other.NonCompliantResource)
            && RelatedResources.ValueEquals(other.RelatedResources)
            && ReasonForNonCompliance.ValueEquals(other.ReasonForNonCompliance)
            && ReasonForNonComplianceCode.ValueEquals(other.ReasonForNonComplianceCode)
            && IsSuppressed.ValueEquals(other.IsSuppressed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingId);
        hash.AddValue(TaskId);
        hash.AddValue(CheckName);
        hash.AddValue(TaskStartTime);
        hash.AddValue(FindingTime);
        hash.AddValue(Severity);
        hash.AddValue(NonCompliantResource);
        hash.AddValue(RelatedResources);
        hash.AddValue(ReasonForNonCompliance);
        hash.AddValue(ReasonForNonComplianceCode);
        hash.AddValue(IsSuppressed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
