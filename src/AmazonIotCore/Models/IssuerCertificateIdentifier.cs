using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record IssuerCertificateIdentifier
{
    /// <summary>
    /// The subject of the issuer certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCertificateSubject")]
    public string? IssuerCertificateSubject { get; init; }

    /// <summary>
    /// The issuer ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerId")]
    public string? IssuerId { get; init; }

    /// <summary>
    /// The issuer certificate serial number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuerCertificateSerialNumber")]
    public string? IssuerCertificateSerialNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
