using System.Text.Json.Serialization;
using AmazonIotCore.Core.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Models;

public record GetServiceEndpointResponse
{
    /// <summary>
    /// The endpoint's service type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceType")]
    public ServiceTypeAwsIoTOperationsApi? ServiceType { get; init; }

    /// <summary>
    /// The service endpoint value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceEndpoint")]
    public string? ServiceEndpoint { get; init; }

    /// <summary>
    /// The Root CA of the server trust certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerTrust")]
    public string? ServerTrust { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
