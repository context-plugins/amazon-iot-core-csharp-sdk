using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record InfluxDbDestinationProperties
{
    /// <summary>
    /// The URL of the InfluxDB instance that the destination writes to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    /// The major version of the InfluxDB instance. Valid values are V2 and V3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("influxDBVersion")]
    public InfluxDbVersion? InfluxDbVersion { get; init; }

    /// <summary>
    /// The ARN or name of the Amazon Web Services Secrets Manager secret that contains the InfluxDB API token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretId")]
    public string? SecretId { get; init; }

    /// <summary>
    /// The type of the secret that contains the InfluxDB API token. Valid values are SecretString and SecretBinary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretType")]
    public SecretType? SecretType { get; init; }

    /// <summary>
    /// The key that is read from the secret value when the secret contains a JSON object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretKey")]
    public string? SecretKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
