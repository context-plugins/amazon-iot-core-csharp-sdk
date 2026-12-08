using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CdmaLocalId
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
