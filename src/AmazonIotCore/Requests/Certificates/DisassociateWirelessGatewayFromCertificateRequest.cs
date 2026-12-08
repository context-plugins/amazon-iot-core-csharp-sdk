namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the DisassociateWirelessGatewayFromCertificate operation.
/// </summary>
public sealed record DisassociateWirelessGatewayFromCertificateRequest
{
    /// <summary>
    /// The ID of the resource to update.
    /// </summary>
    public required string Id { get; init; }
}
