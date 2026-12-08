using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record SessionKeysAbpV11
{
    /// <summary>
    /// The FNwkSIntKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FNwkSIntKey")]
    public string? FNwkSIntKey { get; init; }

    /// <summary>
    /// The SNwkSIntKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SNwkSIntKey")]
    public string? SNwkSIntKey { get; init; }

    /// <summary>
    /// The NwkSEncKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NwkSEncKey")]
    public string? NwkSEncKey { get; init; }

    /// <summary>
    /// The AppSKey value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppSKey")]
    public string? AppSKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
