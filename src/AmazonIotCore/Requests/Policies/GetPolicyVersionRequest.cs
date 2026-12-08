namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicyVersion operation.
/// </summary>
public sealed record GetPolicyVersionRequest
{
    /// <summary>
    /// The name of the policy.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// The policy version ID.
    /// </summary>
    public required string PolicyVersionId { get; init; }
}
