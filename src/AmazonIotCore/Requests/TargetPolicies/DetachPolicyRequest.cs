using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.TargetPolicies;

/// <summary>
/// The inputs of the DetachPolicy operation.
/// </summary>
public sealed record DetachPolicyRequest
{
    /// <summary>
    /// The policy to detach.
    /// </summary>
    public required string PolicyName { get; init; }

    public TargetPoliciesRequestDetachPolicy? Body { get; init; }
}
