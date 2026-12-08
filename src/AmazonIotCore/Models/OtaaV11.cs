using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record OtaaV11
{
    /// <summary>
    /// The AppKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppKey")]
    public string? AppKey { get; init; }

    /// <summary>
    /// The NwkKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NwkKey")]
    public string? NwkKey { get; init; }

    /// <summary>
    /// The JoinEUI value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JoinEui")]
    public string? JoinEui { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
