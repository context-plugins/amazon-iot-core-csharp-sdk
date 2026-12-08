using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.TargetPolicies;

/// <summary>
/// The inputs of the AttachPolicy operation.
/// </summary>
public sealed record AttachPolicyRequest
{
    /// <summary>
    /// The name of the policy to attach.
    /// </summary>
    public required string PolicyName { get; init; }

    public TargetPoliciesRequest? Body { get; init; }
}
