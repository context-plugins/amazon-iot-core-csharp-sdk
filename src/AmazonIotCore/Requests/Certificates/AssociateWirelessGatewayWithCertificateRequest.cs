using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the AssociateWirelessGatewayWithCertificate operation.
/// </summary>
public sealed record AssociateWirelessGatewayWithCertificateRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }

    public WirelessGatewaysCertificateRequest? Body { get; init; }
}
