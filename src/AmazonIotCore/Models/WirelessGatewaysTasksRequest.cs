using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WirelessGatewaysTasksRequest
{
    /// <summary>
    /// The ID of the WirelessGatewayTaskDefinition.
    /// </summary>
    [JsonPropertyName("WirelessGatewayTaskDefinitionId")]
    public required string WirelessGatewayTaskDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
