using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AuditMitigationActionsTaskTarget
{
    /// <summary>
    /// If the task will apply a mitigation action to findings from a specific audit, this value uniquely identifies the audit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditTaskId")]
    public string? AuditTaskId { get; init; }

    /// <summary>
    /// If the task will apply a mitigation action to one or more listed findings, this value uniquely identifies those findings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingIds")]
    public IReadOnlyList<string>? FindingIds { get; init; }

    /// <summary>
    /// Specifies a filter in the form of an audit check and set of reason codes that identify the findings from the audit to which the audit mitigation actions task apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckToReasonCodeFilter")]
    public IReadOnlyDictionary<string, JsonElement>? AuditCheckToReasonCodeFilter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuditMitigationActionsTaskTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AuditTaskId.ValueEquals(other.AuditTaskId)
            && FindingIds.ValueEquals(other.FindingIds)
            && AuditCheckToReasonCodeFilter.ValueEquals(other.AuditCheckToReasonCodeFilter)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AuditTaskId);
        hash.AddValue(FindingIds);
        hash.AddValue(AuditCheckToReasonCodeFilter);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
