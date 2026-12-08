using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record TdscdmaLocalId
{
    /// <summary>
    /// TD-SCDMA UTRA (Universal Terrestrial Radio Access Network) absolute RF channel number (UARFCN).
    /// </summary>
    [JsonPropertyName("Uarfcn")]
    public required int Uarfcn { get; init; }

    /// <summary>
    /// Cell parameters for TD-SCDMA.
    /// </summary>
    [JsonPropertyName("CellParams")]
    public required int CellParams { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
