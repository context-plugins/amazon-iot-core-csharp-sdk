using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record SemtechGnssDetail
{
    /// <summary>
    /// The vendor of the solver object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Provider")]
    public Provider? Provider { get; init; }

    /// <summary>
    /// The type of positioning solver used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsIoTPositionConfigurationsApi? Type { get; init; }

    /// <summary>
    /// The status indicating whether the solver is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsIoTPositionConfigurationsApi? Status { get; init; }

    /// <summary>
    /// Whether forward error correction is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fec")]
    public Fec? Fec { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
