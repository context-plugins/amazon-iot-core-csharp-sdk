using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DocumentParameter
{
    /// <summary>
    /// Key of the map field containing the patterns that need to be replaced in a managed template job document schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    /// Description of the map field containing the patterns that need to be replaced in a managed template job document schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// A regular expression of the patterns that need to be replaced in a managed template job document schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regex")]
    public string? Regex { get; init; }

    /// <summary>
    /// An example illustrating a pattern that need to be replaced in a managed template job document schema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("example")]
    public string? Example { get; init; }

    /// <summary>
    /// Specifies whether a pattern that needs to be replaced in a managed template job document schema is optional or required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optional")]
    public bool? Optional { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
