using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record ClientCertificateConfig
{
    /// <summary>
    /// The ARN of the Lambda function that IoT invokes after mutual TLS authentication during the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientCertificateCallbackArn")]
    public string? ClientCertificateCallbackArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
