using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record MetricsExportConfig
{
    /// <summary>
    /// The MQTT topic that Device Defender Detect should publish messages to for metrics export.
    /// </summary>
    [JsonPropertyName("mqttTopic")]
    public required string MqttTopic
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This role ARN has permission to publish MQTT messages, after which Device Defender Detect can assume the role and publish messages on your behalf.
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
