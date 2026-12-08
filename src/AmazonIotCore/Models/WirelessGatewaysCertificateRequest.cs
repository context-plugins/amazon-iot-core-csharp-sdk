using System;
using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;

namespace AmazonIotCore.Models;

public record WirelessGatewaysCertificateRequest
{
    /// <summary>
    /// The ID of the certificate to associate with the wireless gateway.
    /// </summary>
    [JsonPropertyName("IotCertificateId")]
    public required string IotCertificateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
