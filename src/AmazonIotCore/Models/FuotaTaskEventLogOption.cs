using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record FuotaTaskEventLogOption
{
    [JsonInclude]
    [JsonPropertyName("Event")]
    public string Event { get; private init; } = "Fuota";

    [JsonPropertyName("LogLevel")]
    public required LogLevelAwsIoTLogLevelsApi LogLevel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
