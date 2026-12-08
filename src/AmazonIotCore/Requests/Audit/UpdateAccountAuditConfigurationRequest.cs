using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the UpdateAccountAuditConfiguration operation.
/// </summary>
public sealed record UpdateAccountAuditConfigurationRequest
{
    public AuditConfigurationRequest? Body { get; init; }
}
