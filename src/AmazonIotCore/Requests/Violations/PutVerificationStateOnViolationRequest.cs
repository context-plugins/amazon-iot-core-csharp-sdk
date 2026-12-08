using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Violations;

/// <summary>
/// The inputs of the PutVerificationStateOnViolation operation.
/// </summary>
public sealed record PutVerificationStateOnViolationRequest
{
    /// <summary>
    /// The violation ID.
    /// </summary>
    public required string ViolationId { get; init; }

    public ViolationsVerificationStateRequest? Body { get; init; }
}
