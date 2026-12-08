using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LteNmrObj
{
    /// <summary>
    /// Physical cell ID.
    /// </summary>
    [JsonPropertyName("Pci")]
    public required int Pci { get; init; }

    /// <summary>
    /// E-UTRA (Evolved universal terrestrial Radio Access) absolute radio frequency channel Number (EARFCN).
    /// </summary>
    [JsonPropertyName("Earfcn")]
    public required int Earfcn { get; init; }

    /// <summary>
    /// E-UTRAN (Evolved Universal Terrestrial Radio Access Network) cell global identifier (EUTRANCID).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EutranCid")]
    public int? EutranCid { get; init; }

    /// <summary>
    /// Signal power of the reference signal received, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rsrp")]
    public int? Rsrp { get; init; }

    /// <summary>
    /// Signal quality of the reference Signal received, measured in decibels (dB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rsrq")]
    public double? Rsrq { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
