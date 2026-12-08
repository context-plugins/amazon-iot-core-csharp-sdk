using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record WirelessDeviceImportTaskRequestStartWirelessDeviceImportTask
{
    /// <summary>
    /// The name of the Sidewalk destination that describes the IoT rule to route messages from the devices in the import task that are onboarded to AWS IoT Wireless.
    /// </summary>
    [JsonPropertyName("DestinationName")]
    public required string DestinationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientRequestToken")]
    public string? ClientRequestToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<ApiIotwirelessTag>? Tags { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public PositioningVariantOidcsr? Positioning { get; init; }

    [JsonPropertyName("Sidewalk")]
    public required SidewalkStartImportInfo Sidewalk
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WirelessDeviceImportTaskRequestStartWirelessDeviceImportTask? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationName.ValueEquals(other.DestinationName)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && Tags.ValueEquals(other.Tags)
            && Positioning.ValueEquals(other.Positioning)
            && Sidewalk.ValueEquals(other.Sidewalk)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DestinationName);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(Tags);
        hash.AddValue(Positioning);
        hash.AddValue(Sidewalk);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
