using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WcdmaNmrObj
{
    /// <summary>
    /// WCDMA UTRA Absolute RF Channel Number downlink.
    /// </summary>
    [JsonPropertyName("Uarfcndl")]
    public required int Uarfcndl { get; init; }

    /// <summary>
    /// Primary Scrambling Code.
    /// </summary>
    [JsonPropertyName("Psc")]
    public required int Psc { get; init; }

    /// <summary>
    /// UTRAN (UMTS Terrestrial Radio Access Network) Cell Global Identifier.
    /// </summary>
    [JsonPropertyName("UtranCid")]
    public required int UtranCid { get; init; }

    /// <summary>
    /// Received Signal Code Power (signal power) (dBm)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rscp")]
    public int? Rscp { get; init; }

    /// <summary>
    /// Path loss, or path attenuation, is the reduction in power density of an electromagnetic wave as it propagates through space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PathLoss")]
    public int? PathLoss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
