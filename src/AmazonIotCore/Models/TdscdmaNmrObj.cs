using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TdscdmaNmrObj
{
    /// <summary>
    /// TD-SCDMA UTRA (Universal Terrestrial Radio Access Network) absolute RF channel number.
    /// </summary>
    [JsonPropertyName("Uarfcn")]
    public required int Uarfcn { get; init; }

    /// <summary>
    /// Cell parameters for TD-SCDMA network measurement reports object.
    /// </summary>
    [JsonPropertyName("CellParams")]
    public required int CellParams { get; init; }

    /// <summary>
    /// UTRAN (UMTS Terrestrial Radio Access Network) cell global identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UtranCid")]
    public int? UtranCid { get; init; }

    /// <summary>
    /// Code power of the received signal, measured in decibel-milliwatts (dBm).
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
