using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicyVersion operation.
/// </summary>
public sealed record CreatePolicyVersionRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// Specifies whether the policy version is set as the default. When this parameter is true, the new policy version becomes the operative version (that is, the version that is in effect for the certificates to which the policy is attached).
    /// </summary>
    public bool? SetAsDefault { get; init; }

    public PoliciesVersionRequest? Body { get; init; }
}
