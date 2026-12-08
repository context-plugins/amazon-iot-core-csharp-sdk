using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CreateThingTypeResponse
{
    /// <summary>
    /// The name of the thing type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeName")]
    public string? ThingTypeName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the thing type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeArn")]
    public string? ThingTypeArn { get; init; }

    /// <summary>
    /// The thing type ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingTypeId")]
    public string? ThingTypeId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
