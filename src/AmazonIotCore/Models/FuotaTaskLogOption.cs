using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record FuotaTaskLogOption
{
    /// <summary>
    /// The FUOTA task type.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Type")]
    public string Type { get; private init; } = "LoRaWAN";

    [JsonPropertyName("LogLevel")]
    public required LogLevelAwsIoTLogLevelsApi LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Events")]
    public IReadOnlyList<FuotaTaskEventLogOption>? Events { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FuotaTaskLogOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && LogLevel.ValueEquals(other.LogLevel)
            && Events.ValueEquals(other.Events)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(LogLevel);
        hash.AddValue(Events);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
