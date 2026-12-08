using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ProvisioningHook
{
    /// <summary>
    /// The payload that was sent to the target function. Note: Only Lambda functions are currently supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payloadVersion")]
    public string? PayloadVersion { get; init; }

    /// <summary>
    /// The ARN of the target function. Note: Only Lambda functions are currently supported.
    /// </summary>
    [JsonPropertyName("targetArn")]
    public required string TargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
