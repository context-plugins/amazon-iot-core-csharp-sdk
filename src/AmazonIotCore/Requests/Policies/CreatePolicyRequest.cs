using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicy operation.
/// </summary>
public sealed record CreatePolicyRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }

    public PoliciesRequest? Body { get; init; }
}
