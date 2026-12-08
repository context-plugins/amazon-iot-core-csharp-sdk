namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the DeleteAccountAuditConfiguration operation.
/// </summary>
public sealed record DeleteAccountAuditConfigurationRequest
{
    /// <summary>
    /// If true, all scheduled audits are deleted.
    /// </summary>
    public bool? DeleteScheduledAudits { get; init; }
}
