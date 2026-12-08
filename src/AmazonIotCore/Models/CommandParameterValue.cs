using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CommandParameterValue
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
    /// An attribute of type Integer (Thirty-Two Bits).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("I")]
    public int? I { get; init; }

    /// <summary>
    /// An attribute of type Long.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("L")]
    public int? L { get; init; }

    /// <summary>
    /// An attribute of type Double (Sixty-Four Bits).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("D")]
    public double? D { get; init; }

    /// <summary>
    /// An attribute of type Binary. For example: "B": "dGhpcyB0ZXh0IGlzIGJhc2U2NC1lbmNvZGVk"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BIN")]
    public string? Bin { get; init; }

    /// <summary>
    /// An attribute of type unsigned long.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UL")]
    public string? Ul { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
