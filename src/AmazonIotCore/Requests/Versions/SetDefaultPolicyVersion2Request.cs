namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the SetDefaultPolicyVersion2 operation.
/// </summary>
public sealed record SetDefaultPolicyVersion2Request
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
