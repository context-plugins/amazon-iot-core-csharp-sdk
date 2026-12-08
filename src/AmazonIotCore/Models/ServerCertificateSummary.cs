using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record ServerCertificateSummary
{
    /// <summary>
    /// The ARN of the server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateArn")]
    public string? ServerCertificateArn { get; init; }

    /// <summary>
    /// The status of the server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateStatus")]
    public ServerCertificateStatus? ServerCertificateStatus { get; init; }

    /// <summary>
    /// Details that explain the status of the server certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverCertificateStatusDetail")]
    public string? ServerCertificateStatusDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
