namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the GetPolicyVersion2 operation.
/// </summary>
public sealed record GetPolicyVersion2Request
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
