using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeAccountAuditConfigurationResponse
{
    /// <summary>
    /// The ARN of the role that grants permission to IoT to access information about your devices, policies, certificates, and other items as required when performing an audit. On the first call to UpdateAccountAuditConfiguration, this parameter is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// Information about the targets to which audit notifications are sent for this account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditNotificationTargetConfigurations")]
    public IReadOnlyDictionary<string, AuditNotificationTarget>? AuditNotificationTargetConfigurations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Which audit checks are enabled and disabled for this account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditCheckConfigurations")]
    public IReadOnlyDictionary<string, AuditCheckConfiguration>? AuditCheckConfigurations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAccountAuditConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && AuditNotificationTargetConfigurations.ValueEquals(other.AuditNotificationTargetConfigurations)
            && AuditCheckConfigurations.ValueEquals(other.AuditCheckConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(AuditNotificationTargetConfigurations);
        hash.AddValue(AuditCheckConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
