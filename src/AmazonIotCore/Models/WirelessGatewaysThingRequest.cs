using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WirelessGatewaysThingRequest
{
    /// <summary>
    /// The ARN of the thing to associate with the wireless gateway.
    /// </summary>
    [JsonPropertyName("ThingArn")]
    public required string ThingArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
