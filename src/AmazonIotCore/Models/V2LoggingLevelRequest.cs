using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record V2LoggingLevelRequest
{
    [JsonPropertyName("logTarget")]
    public required LogTarget LogTarget
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The log level.
    /// </summary>
    [JsonPropertyName("logLevel")]
    public required LogLevelV2LoggingLevelRequest LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
