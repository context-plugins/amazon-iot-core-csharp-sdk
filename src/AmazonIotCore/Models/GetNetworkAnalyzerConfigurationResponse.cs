using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GetNetworkAnalyzerConfigurationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TraceContent")]
    public TraceContent? TraceContent { get; init; }

    /// <summary>
    /// List of wireless device resources that have been added to the network analyzer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDevices")]
    public IReadOnlyList<string>? WirelessDevices { get; init; }

    /// <summary>
    /// List of wireless gateway resources that have been added to the network analyzer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGateways")]
    public IReadOnlyList<string>? WirelessGateways { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name of the new resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// List of multicast group resources that have been added to the network analyzer configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastGroups")]
    public IReadOnlyList<string>? MulticastGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetNetworkAnalyzerConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TraceContent.ValueEquals(other.TraceContent)
            && WirelessDevices.ValueEquals(other.WirelessDevices)
            && WirelessGateways.ValueEquals(other.WirelessGateways)
            && Description.ValueEquals(other.Description)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && MulticastGroups.ValueEquals(other.MulticastGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TraceContent);
        hash.AddValue(WirelessDevices);
        hash.AddValue(WirelessGateways);
        hash.AddValue(Description);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(MulticastGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
