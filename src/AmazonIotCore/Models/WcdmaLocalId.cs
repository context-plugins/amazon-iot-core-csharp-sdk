using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WcdmaLocalId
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
