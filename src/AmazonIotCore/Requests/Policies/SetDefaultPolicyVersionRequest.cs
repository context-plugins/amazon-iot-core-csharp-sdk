namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the SetDefaultPolicyVersion operation.
/// </summary>
public sealed record SetDefaultPolicyVersionRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }

    /// <summary>
    /// The policy version ID.
    /// </summary>
    public required string PolicyVersionId { get; init; }
}
