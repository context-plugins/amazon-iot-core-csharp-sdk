using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetWirelessGatewayStatisticsResponse
{
    /// <summary>
    /// The ID of the wireless gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayId")]
    public string? WirelessGatewayId { get; init; }

    /// <summary>
    /// The date and time when the most recent uplink was received. This value is only valid for 3 months.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUplinkReceivedAt")]
    public string? LastUplinkReceivedAt { get; init; }

    /// <summary>
    /// The connection status of the wireless gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionStatus")]
    public ConnectionStatus? ConnectionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
