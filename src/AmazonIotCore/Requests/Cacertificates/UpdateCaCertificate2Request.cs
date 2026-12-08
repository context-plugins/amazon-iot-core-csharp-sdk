using AmazonIotCore.Models;
using AmazonIotCore.Models.Enums;

namespace AmazonIotCore.Requests.Cacertificates;

/// <summary>
/// The inputs of the UpdateCaCertificate2 operation.
/// </summary>
public sealed record UpdateCaCertificate2Request
{
    /// <summary>
    /// The CA certificate identifier.
    /// </summary>
    public required string CertificateId { get; init; }

    /// <summary>
    /// The updated status of the CA certificate. Note: The status value REGISTER_INACTIVE is deprecated and should not be used.
    /// </summary>
    public NewStatus? NewStatus { get; init; }

    /// <summary>
    /// The new value for the auto registration status. Valid values are: "ENABLE" or "DISABLE".
    /// </summary>
    public NewAutoRegistrationStatus? NewAutoRegistrationStatus { get; init; }

    public CacertificateRequest? Body { get; init; }
}
