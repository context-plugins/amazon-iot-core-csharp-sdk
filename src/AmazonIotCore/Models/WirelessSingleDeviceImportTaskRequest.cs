using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record WirelessSingleDeviceImportTaskRequest
{
    /// <summary>
    /// The name of the Sidewalk destination that describes the IoT rule to route messages from the device in the import task that will be onboarded to AWS IoT Wireless.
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

    /// <summary>
    /// The name of the wireless device for which an import task is being started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceName")]
    public string? DeviceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<ApiIotwirelessTag>? Tags { get; init; }

    /// <summary>
    /// The integration status of the Device Location feature for Sidewalk devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Positioning")]
    public Positioning? Positioning { get; init; }

    [JsonPropertyName("Sidewalk")]
    public required SidewalkSingleStartImportInfo Sidewalk
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WirelessSingleDeviceImportTaskRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DestinationName.ValueEquals(other.DestinationName)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && DeviceName.ValueEquals(other.DeviceName)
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
        hash.AddValue(DeviceName);
        hash.AddValue(Tags);
        hash.AddValue(Positioning);
        hash.AddValue(Sidewalk);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
