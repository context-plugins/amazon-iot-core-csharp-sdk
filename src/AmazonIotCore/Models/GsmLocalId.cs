using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GsmLocalId
{
    /// <summary>
    /// GSM base station identity code (BSIC).
    /// </summary>
    [JsonPropertyName("Bsic")]
    public required int Bsic { get; init; }

    /// <summary>
    /// GSM broadcast control channel.
    /// </summary>
    [JsonPropertyName("Bcch")]
    public required int Bcch { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
