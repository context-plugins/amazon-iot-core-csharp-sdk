using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record AlertTarget
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the notification target to which alerts are sent.
    /// </summary>
    [JsonPropertyName("alertTargetArn")]
    public required string AlertTargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the role that grants permission to send alerts to the notification target.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
