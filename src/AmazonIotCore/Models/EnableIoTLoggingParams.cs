using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record EnableIoTLoggingParams
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used for logging.
    /// </summary>
    [JsonPropertyName("roleArnForLogging")]
    public required string RoleArnForLogging
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the type of information to be logged.
    /// </summary>
    [JsonPropertyName("logLevel")]
    public required LogLevelEnum LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
