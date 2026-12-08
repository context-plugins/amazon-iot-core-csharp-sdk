using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record DakCertificateMetadata
{
    /// <summary>
    /// The certificate ID for the DAK.
    /// </summary>
    [JsonPropertyName("CertificateId")]
    public required string CertificateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of signatures that the DAK can sign. A value of -1 indicates that there's no device limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAllowedSignature")]
    public int? MaxAllowedSignature { get; init; }

    /// <summary>
    /// Whether factory support has been enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FactorySupport")]
    public bool? FactorySupport { get; init; }

    /// <summary>
    /// The advertised product ID (APID) that's used for pre-production and production applications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApId")]
    public string? ApId { get; init; }

    /// <summary>
    /// The device type ID that's used for prototyping applications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceTypeId")]
    public string? DeviceTypeId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
