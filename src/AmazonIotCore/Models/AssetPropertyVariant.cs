using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AssetPropertyVariant
{
    /// <summary>
    /// Optional. The string value of the value entry. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stringValue")]
    public string? StringValue { get; init; }

    /// <summary>
    /// Optional. A string that contains the integer value of the value entry. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integerValue")]
    public string? IntegerValue { get; init; }

    /// <summary>
    /// Optional. A string that contains the double value of the value entry. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("doubleValue")]
    public string? DoubleValue { get; init; }

    /// <summary>
    /// Optional. A string that contains the boolean value (true or false) of the value entry. Accepts substitution templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("booleanValue")]
    public string? BooleanValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
