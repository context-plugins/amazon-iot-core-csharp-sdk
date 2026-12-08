namespace AmazonIotCore.Requests.Certificates;

/// <summary>
/// The inputs of the GetWirelessGatewayCertificate operation.
/// </summary>
public sealed record GetWirelessGatewayCertificateRequest
{
    /// <summary>
    /// The ID of the resource to get.
    /// </summary>
    public required string Id { get; init; }
}
