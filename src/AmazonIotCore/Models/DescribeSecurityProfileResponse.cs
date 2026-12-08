using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DescribeSecurityProfileResponse
{
    /// <summary>
    /// The name of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileName")]
    public string? SecurityProfileName { get; init; }

    /// <summary>
    /// The ARN of the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileArn")]
    public string? SecurityProfileArn { get; init; }

    /// <summary>
    /// A description of the security profile (associated with the security profile when it was created or updated).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityProfileDescription")]
    public string? SecurityProfileDescription { get; init; }

    /// <summary>
    /// Specifies the behaviors that, when violated by a device (thing), cause an alert.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("behaviors")]
    public IReadOnlyList<Behavior>? Behaviors { get; init; }

    /// <summary>
    /// Where the alerts are sent. (Alerts are always sent to the console.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alertTargets")]
    public IReadOnlyDictionary<string, AlertTarget>? AlertTargets
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Please use DescribeSecurityProfileResponse$additionalMetricsToRetainV2 instead. A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's behaviors, but it is also retained for any metric specified here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetain")]
    public IReadOnlyList<string>? AdditionalMetricsToRetain { get; init; }

    /// <summary>
    /// A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's behaviors, but it is also retained for any metric specified here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetainV2")]
    public IReadOnlyList<MetricToRetain>? AdditionalMetricsToRetainV2 { get; init; }

    /// <summary>
    /// The version of the security profile. A new version is generated whenever the security profile is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>
    /// The time the security profile was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The time the security profile was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsExportConfig")]
    public MetricsExportConfig? MetricsExportConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSecurityProfileResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileName.ValueEquals(other.SecurityProfileName)
            && SecurityProfileArn.ValueEquals(other.SecurityProfileArn)
            && SecurityProfileDescription.ValueEquals(other.SecurityProfileDescription)
            && Behaviors.ValueEquals(other.Behaviors)
            && AlertTargets.ValueEquals(other.AlertTargets)
            && AdditionalMetricsToRetain.ValueEquals(other.AdditionalMetricsToRetain)
            && AdditionalMetricsToRetainV2.ValueEquals(other.AdditionalMetricsToRetainV2)
            && Version.ValueEquals(other.Version)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && MetricsExportConfig.ValueEquals(other.MetricsExportConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileName);
        hash.AddValue(SecurityProfileArn);
        hash.AddValue(SecurityProfileDescription);
        hash.AddValue(Behaviors);
        hash.AddValue(AlertTargets);
        hash.AddValue(AdditionalMetricsToRetain);
        hash.AddValue(AdditionalMetricsToRetainV2);
        hash.AddValue(Version);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(MetricsExportConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
