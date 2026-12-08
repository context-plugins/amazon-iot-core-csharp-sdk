using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record CertificatesRequest
{
    /// <summary>
    /// The certificate signing request (CSR).
    /// </summary>
    [JsonPropertyName("certificateSigningRequest")]
    public required string CertificateSigningRequest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
