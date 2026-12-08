using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Extensions;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ParticipatingGateways
{
    /// <summary>
    /// Indicates whether to send the downlink message in sequential mode or concurrent mode, or to use only the chosen gateways from the previous uplink message transmission.
    /// </summary>
    [JsonPropertyName("DownlinkMode")]
    public required DownlinkMode DownlinkMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of gateways that you want to use for sending the downlink data traffic.
    /// </summary>
    [JsonPropertyName("GatewayList")]
    public required IReadOnlyList<GatewayListItem> GatewayList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The duration of time for which AWS IoT Core for LoRaWAN will wait before transmitting the payload to the next gateway.
    /// </summary>
    [JsonPropertyName("TransmissionInterval")]
    public required int TransmissionInterval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ParticipatingGateways? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DownlinkMode.ValueEquals(other.DownlinkMode)
            && GatewayList.ValueEquals(other.GatewayList)
            && TransmissionInterval.ValueEquals(other.TransmissionInterval)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DownlinkMode);
        hash.AddValue(GatewayList);
        hash.AddValue(TransmissionInterval);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
