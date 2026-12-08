using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ListDevicesForWirelessDeviceImportTaskResponse
{
    /// <summary>
    /// The token to use to get the next set of results, or null if there are no additional results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The name of the Sidewalk destination that describes the IoT rule to route messages received from devices in an import task that are onboarded to AWS IoT Wireless.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationName")]
    public string? DestinationName { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningVariantOidcsr? Positioning { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sidewalk")]
    public SidewalkListDevicesForImportInfo? Sidewalk { get; init; }

    /// <summary>
    /// List of wireless devices in an import task and their onboarding status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImportedWirelessDeviceList")]
    public IReadOnlyList<ImportedWirelessDevice>? ImportedWirelessDeviceList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListDevicesForWirelessDeviceImportTaskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && DestinationName.ValueEquals(other.DestinationName)
            && Positioning.ValueEquals(other.Positioning)
            && Sidewalk.ValueEquals(other.Sidewalk)
            && ImportedWirelessDeviceList.ValueEquals(other.ImportedWirelessDeviceList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(DestinationName);
        hash.AddValue(Positioning);
        hash.AddValue(Sidewalk);
        hash.AddValue(ImportedWirelessDeviceList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
