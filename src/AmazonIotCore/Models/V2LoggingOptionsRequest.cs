using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record V2LoggingOptionsRequest
{
    /// <summary>
    /// The ARN of the role that allows IoT to write to Cloudwatch logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The default logging level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultLogLevel")]
    public DefaultLogLevelV2LoggingOptionsRequest? DefaultLogLevel { get; init; }

    /// <summary>
    /// If true all logs are disabled. The default is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disableAllLogs")]
    public bool? DisableAllLogs { get; init; }

    /// <summary>
    /// The list of event configurations that override account-level logging.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eventConfigurations")]
    public IReadOnlyList<LogEventConfiguration>? EventConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V2LoggingOptionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && DefaultLogLevel.ValueEquals(other.DefaultLogLevel)
            && DisableAllLogs.ValueEquals(other.DisableAllLogs)
            && EventConfigurations.ValueEquals(other.EventConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(DefaultLogLevel);
        hash.AddValue(DisableAllLogs);
        hash.AddValue(EventConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
