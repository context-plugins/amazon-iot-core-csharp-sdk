using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Audit;

/// <summary>
/// The inputs of the StartOnDemandAuditTask operation.
/// </summary>
public sealed record StartOnDemandAuditTaskRequest
{
    public AuditTasksRequest? Body { get; init; }
}
