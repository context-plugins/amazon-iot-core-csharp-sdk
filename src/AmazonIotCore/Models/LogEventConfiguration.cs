using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record LogEventConfiguration
{
    /// <summary>
    /// The type of event to log. These include event types like Connect, Publish, and Disconnect.
    /// </summary>
    [JsonPropertyName("eventType")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The logging level for the specified event type. Determines the verbosity of log messages generated for this event type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logLevel")]
    public LogLevelAwsIoTOperationsApi? LogLevel { get; init; }

    /// <summary>
    /// CloudWatch Log Group for event-based logging. Specifies where log events should be sent. The log destination for event-based logging overrides default Log Group for the specified event type and applies to all resources associated with that event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logDestination")]
    public string? LogDestination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
