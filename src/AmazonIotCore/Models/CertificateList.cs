using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record CertificateList
{
    /// <summary>
    /// The certificate chain algorithm provided by sidewalk.
    /// </summary>
    [JsonPropertyName("SigningAlg")]
    public required SigningAlg SigningAlg
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of the chosen sidewalk certificate.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
