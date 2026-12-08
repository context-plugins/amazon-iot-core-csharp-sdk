using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record GsmNmrObj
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

    /// <summary>
    /// Rx level, which is the received signal power, measured in dBm (decibel-milliwatts).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RxLevel")]
    public int? RxLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalIdentity")]
    public GlobalIdentity? GlobalIdentity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
