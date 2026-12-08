using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record NetworkAnalyzerConfigurationsRequestUpdateNetworkAnalyzerConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TraceContent")]
    public TraceContent? TraceContent { get; init; }

    /// <summary>
    /// Wireless device resources to add to the network analyzer configuration. Provide the WirelessDeviceId of the resource to add in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDevicesToAdd")]
    public IReadOnlyList<string>? WirelessDevicesToAdd { get; init; }

    /// <summary>
    /// Wireless device resources to remove from the network analyzer configuration. Provide the WirelessDeviceId of the resources to remove in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessDevicesToRemove")]
    public IReadOnlyList<string>? WirelessDevicesToRemove { get; init; }

    /// <summary>
    /// Wireless gateway resources to add to the network analyzer configuration. Provide the WirelessGatewayId of the resource to add in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewaysToAdd")]
    public IReadOnlyList<string>? WirelessGatewaysToAdd { get; init; }

    /// <summary>
    /// Wireless gateway resources to remove from the network analyzer configuration. Provide the WirelessGatewayId of the resources to remove in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewaysToRemove")]
    public IReadOnlyList<string>? WirelessGatewaysToRemove { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Multicast group resources to add to the network analyzer configuration. Provide the MulticastGroupId of the resource to add in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastGroupsToAdd")]
    public IReadOnlyList<string>? MulticastGroupsToAdd { get; init; }

    /// <summary>
    /// Multicast group resources to remove from the network analyzer configuration. Provide the MulticastGroupId of the resources to remove in the input array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MulticastGroupsToRemove")]
    public IReadOnlyList<string>? MulticastGroupsToRemove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkAnalyzerConfigurationsRequestUpdateNetworkAnalyzerConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TraceContent.ValueEquals(other.TraceContent)
            && WirelessDevicesToAdd.ValueEquals(other.WirelessDevicesToAdd)
            && WirelessDevicesToRemove.ValueEquals(other.WirelessDevicesToRemove)
            && WirelessGatewaysToAdd.ValueEquals(other.WirelessGatewaysToAdd)
            && WirelessGatewaysToRemove.ValueEquals(other.WirelessGatewaysToRemove)
            && Description.ValueEquals(other.Description)
            && MulticastGroupsToAdd.ValueEquals(other.MulticastGroupsToAdd)
            && MulticastGroupsToRemove.ValueEquals(other.MulticastGroupsToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TraceContent);
        hash.AddValue(WirelessDevicesToAdd);
        hash.AddValue(WirelessDevicesToRemove);
        hash.AddValue(WirelessGatewaysToAdd);
        hash.AddValue(WirelessGatewaysToRemove);
        hash.AddValue(Description);
        hash.AddValue(MulticastGroupsToAdd);
        hash.AddValue(MulticastGroupsToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
