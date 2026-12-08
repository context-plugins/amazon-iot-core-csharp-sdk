using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ThingGroupsRemoveThingFromThingGroupRequest
{
    /// <summary>
    /// The group name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupName")]
    public string? ThingGroupName { get; init; }

    /// <summary>
    /// The group ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupArn")]
    public string? ThingGroupArn { get; init; }

    /// <summary>
    /// The name of the thing to remove from the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingName")]
    public string? ThingName { get; init; }

    /// <summary>
    /// The ARN of the thing to remove from the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingArn")]
    public string? ThingArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
