using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CdmaNmrObj
{
    /// <summary>
    /// Pseudo-noise offset, which is a characteristic of the signal from a cell on a radio tower.
    /// </summary>
    [JsonPropertyName("PnOffset")]
    public required int PnOffset { get; init; }

    /// <summary>
    /// CDMA channel information.
    /// </summary>
    [JsonPropertyName("CdmaChannel")]
    public required int CdmaChannel { get; init; }

    /// <summary>
    /// Transmit power level of the pilot signal, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PilotPower")]
    public int? PilotPower { get; init; }

    /// <summary>
    /// CDMA base station ID (BSID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaseStationId")]
    public int? BaseStationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
