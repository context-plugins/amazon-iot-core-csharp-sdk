using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record DescribeThingGroupResponse
{
    /// <summary>
    /// The name of the thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupName")]
    public string? ThingGroupName { get; init; }

    /// <summary>
    /// The thing group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupId")]
    public string? ThingGroupId { get; init; }

    /// <summary>
    /// The thing group ARN.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupArn")]
    public string? ThingGroupArn { get; init; }

    /// <summary>
    /// The version of the thing group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupProperties")]
    public ThingGroupProperties? ThingGroupProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thingGroupMetadata")]
    public ThingGroupMetadata? ThingGroupMetadata { get; init; }

    /// <summary>
    /// The dynamic thing group index name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("indexName")]
    public string? IndexName { get; init; }

    /// <summary>
    /// The dynamic thing group search query string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryString")]
    public string? QueryString { get; init; }

    /// <summary>
    /// The dynamic thing group query version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryVersion")]
    public string? QueryVersion { get; init; }

    /// <summary>
    /// The dynamic thing group status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsIoTThingGroupsApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
