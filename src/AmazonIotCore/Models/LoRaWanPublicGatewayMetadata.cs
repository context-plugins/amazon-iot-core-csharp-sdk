using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanPublicGatewayMetadata
{
    /// <summary>
    /// The ID of the LoRaWAN public network provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderNetId")]
    public string? ProviderNetId { get; init; }

    /// <summary>
    /// The ID of the gateways that are operated by the network provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The RSSI (received signal strength indicator) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rssi")]
    public double? Rssi { get; init; }

    /// <summary>
    /// The SNR (signal to noise ratio) value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Snr")]
    public double? Snr { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RfRegion")]
    public string? RfRegion { get; init; }

    /// <summary>
    /// Boolean that indicates whether downlink is allowed using the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DlAllowed")]
    public bool? DlAllowed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
