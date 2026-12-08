using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetWirelessGatewayTaskResponse
{
    /// <summary>
    /// The ID of the wireless gateway.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayId")]
    public string? WirelessGatewayId { get; init; }

    /// <summary>
    /// The ID of the WirelessGatewayTask.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WirelessGatewayTaskDefinitionId")]
    public string? WirelessGatewayTaskDefinitionId { get; init; }

    /// <summary>
    /// The date and time when the most recent uplink was received. This value is only valid for 3 months.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUplinkReceivedAt")]
    public string? LastUplinkReceivedAt { get; init; }

    /// <summary>
    /// The date and time when the task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskCreatedAt")]
    public string? TaskCreatedAt { get; init; }

    /// <summary>
    /// The status of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsIoTTasksApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
