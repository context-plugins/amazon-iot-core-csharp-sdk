namespace AmazonIotCore.Requests.KeysAndCertificate;

/// <summary>
/// The inputs of the CreateKeysAndCertificate operation.
/// </summary>
public sealed record CreateKeysAndCertificateRequest
{
    /// <summary>
    /// Specifies whether the certificate is active.
    /// </summary>
    public bool? SetAsActive { get; init; }
}
