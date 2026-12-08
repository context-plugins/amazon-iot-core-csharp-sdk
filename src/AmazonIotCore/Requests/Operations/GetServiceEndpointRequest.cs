using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Operations;

/// <summary>
/// The inputs of the GetServiceEndpoint operation.
/// </summary>
public sealed record GetServiceEndpointRequest
{
    /// <summary>
    /// The service type for which to get endpoint information about. Can be CUPS for the Configuration and Update Server endpoint, or LNS for the LoRaWAN Network Server endpoint.
    /// </summary>
    public ServiceTypeGetServiceEndpoint? ServiceType { get; init; }
}
