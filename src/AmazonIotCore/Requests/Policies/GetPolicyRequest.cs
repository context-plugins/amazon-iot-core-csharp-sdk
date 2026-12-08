namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyRequest
{
    /// <summary>
    /// The name of the policy.
    /// </summary>
    public required string PolicyName { get; init; }
}
