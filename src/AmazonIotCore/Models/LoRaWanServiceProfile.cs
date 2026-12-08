using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record LoRaWanServiceProfile
{
    /// <summary>
    /// The AddGWMetaData value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddGwMetadata")]
    public bool? AddGwMetadata { get; init; }

    /// <summary>
    /// The DrMin value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrMin")]
    public int? DrMin { get; init; }

    /// <summary>
    /// The DrMax value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrMax")]
    public int? DrMax { get; init; }

    /// <summary>
    /// The PRAllowed value that describes whether passive roaming is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrAllowed")]
    public bool? PrAllowed { get; init; }

    /// <summary>
    /// The RAAllowed value that describes whether roaming activation is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RaAllowed")]
    public bool? RaAllowed { get; init; }

    /// <summary>
    /// The Transmit Power Index minimum. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TxPowerIndexMin")]
    public int? TxPowerIndexMin { get; init; }

    /// <summary>
    /// The Transmit Power Index maximum. Default: 15
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TxPowerIndexMax")]
    public int? TxPowerIndexMax { get; init; }

    /// <summary>
    /// The minimum number of transmissions. Default: 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NbTransMin")]
    public int? NbTransMin { get; init; }

    /// <summary>
    /// The maximum number of transmissions. Default: 3
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NbTransMax")]
    public int? NbTransMax { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
