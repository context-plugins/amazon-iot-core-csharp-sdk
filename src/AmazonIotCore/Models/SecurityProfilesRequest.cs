using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SecurityProfilesRequest
{
    /// <summary>
    /// A description of the security profile.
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
    /// Specifies the destinations to which alerts are sent. (Alerts are always sent to the console.) Alerts are generated when a device (thing) violates a behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alertTargets")]
    public IReadOnlyDictionary<string, AlertTarget>? AlertTargets
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Please use CreateSecurityProfileRequest$additionalMetricsToRetainV2 instead. A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's behaviors, but it is also retained for any metric specified here. Can be used with custom metrics; cannot be used with dimensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetain")]
    public IReadOnlyList<string>? AdditionalMetricsToRetain { get; init; }

    /// <summary>
    /// A list of metrics whose data is retained (stored). By default, data is retained for any metric used in the profile's behaviors, but it is also retained for any metric specified here. Can be used with custom metrics; cannot be used with dimensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalMetricsToRetainV2")]
    public IReadOnlyList<MetricToRetain>? AdditionalMetricsToRetainV2 { get; init; }

    /// <summary>
    /// Metadata that can be used to manage the security profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metricsExportConfig")]
    public MetricsExportConfig? MetricsExportConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityProfileDescription.ValueEquals(other.SecurityProfileDescription)
            && Behaviors.ValueEquals(other.Behaviors)
            && AlertTargets.ValueEquals(other.AlertTargets)
            && AdditionalMetricsToRetain.ValueEquals(other.AdditionalMetricsToRetain)
            && AdditionalMetricsToRetainV2.ValueEquals(other.AdditionalMetricsToRetainV2)
            && Tags.ValueEquals(other.Tags)
            && MetricsExportConfig.ValueEquals(other.MetricsExportConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityProfileDescription);
        hash.AddValue(Behaviors);
        hash.AddValue(AlertTargets);
        hash.AddValue(AdditionalMetricsToRetain);
        hash.AddValue(AdditionalMetricsToRetainV2);
        hash.AddValue(Tags);
        hash.AddValue(MetricsExportConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
