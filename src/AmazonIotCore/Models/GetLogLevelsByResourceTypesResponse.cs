using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetLogLevelsByResourceTypesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultLogLevel")]
    public DefaultLogLevel? DefaultLogLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayLogOptions")]
    public IReadOnlyList<WirelessGatewayLogOption>? WirelessGatewayLogOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDeviceLogOptions")]
    public IReadOnlyList<WirelessDeviceLogOption>? WirelessDeviceLogOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FuotaTaskLogOptions")]
    public IReadOnlyList<FuotaTaskLogOption>? FuotaTaskLogOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetLogLevelsByResourceTypesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultLogLevel.ValueEquals(other.DefaultLogLevel)
            && WirelessGatewayLogOptions.ValueEquals(other.WirelessGatewayLogOptions)
            && WirelessDeviceLogOptions.ValueEquals(other.WirelessDeviceLogOptions)
            && FuotaTaskLogOptions.ValueEquals(other.FuotaTaskLogOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultLogLevel);
        hash.AddValue(WirelessGatewayLogOptions);
        hash.AddValue(WirelessDeviceLogOptions);
        hash.AddValue(FuotaTaskLogOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
