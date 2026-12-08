using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CertificateRegisterRequestAwsIoTCertificatesApi
{
    /// <summary>
    /// The certificate data, in PEM format.
    /// </summary>
    [JsonPropertyName("certificatePem")]
    public required string CertificatePem
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CA certificate used to sign the device certificate being registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caCertificatePem")]
    public string? CaCertificatePem { get; init; }

    /// <summary>
    /// The status of the register certificate request. Valid values that you can use include ACTIVE, INACTIVE, and REVOKED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCertificateRegisterRequest? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
