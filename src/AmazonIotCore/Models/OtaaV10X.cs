using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record OtaaV10X
{
    /// <summary>
    /// The AppKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppKey")]
    public string? AppKey { get; init; }

    /// <summary>
    /// The AppEUI value. You specify this value when using LoRaWAN versions v1.0.2 or v1.0.3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppEui")]
    public string? AppEui { get; init; }

    /// <summary>
    /// The JoinEUI value. You specify this value instead of the AppEUI when using LoRaWAN version v1.0.4.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JoinEui")]
    public string? JoinEui { get; init; }

    /// <summary>
    /// The GenAppKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GenAppKey")]
    public string? GenAppKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
