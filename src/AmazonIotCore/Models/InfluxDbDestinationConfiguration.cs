using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record InfluxDbDestinationConfiguration
{
    /// <summary>
    /// The URL of the InfluxDB instance to write to.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The major version of the InfluxDB instance. Valid values are V2 and V3.
    /// </summary>
    [JsonPropertyName("influxDBVersion")]
    public required InfluxDbVersion InfluxDbVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN or name of the Amazon Web Services Secrets Manager secret that contains the InfluxDB API token.
    /// </summary>
    [JsonPropertyName("secretId")]
    public required string SecretId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the secret that contains the InfluxDB API token. Valid values are SecretString and SecretBinary. If omitted, IoT reads the secret as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretType")]
    public SecretTypeInfluxDbDestinationConfiguration? SecretType { get; init; }

    /// <summary>
    /// The key to read from the secret value when the secret contains a JSON object. If omitted, IoT uses the entire secret value as the InfluxDB API token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretKey")]
    public string? SecretKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
