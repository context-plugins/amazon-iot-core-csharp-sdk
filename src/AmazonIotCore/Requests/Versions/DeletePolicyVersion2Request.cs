namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the DeletePolicyVersion2 operation.
/// </summary>
public sealed record DeletePolicyVersion2Request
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
