using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CommandExecutionResult
{
    /// <summary>
    /// An attribute of type String. For example: "S": "Hello"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S")]
    public string? S { get; init; }

    /// <summary>
    /// An attribute of type Boolean. For example: "BOOL": true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("B")]
    public bool? B { get; init; }

    /// <summary>
    /// An attribute of type Binary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BIN")]
    public string? Bin { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
