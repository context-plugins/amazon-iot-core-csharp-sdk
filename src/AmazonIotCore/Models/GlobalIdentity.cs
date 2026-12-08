using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GlobalIdentity
{
    /// <summary>
    /// Location area code of the global identity.
    /// </summary>
    [JsonPropertyName("Lac")]
    public required int Lac { get; init; }

    /// <summary>
    /// GERAN (GSM EDGE Radio Access Network) cell global identifier.
    /// </summary>
    [JsonPropertyName("GeranCid")]
    public required int GeranCid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
