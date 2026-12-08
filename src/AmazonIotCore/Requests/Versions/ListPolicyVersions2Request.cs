namespace AmazonIotCore.Requests.Versions;

/// <summary>
/// The inputs of the ListPolicyVersions2 operation.
/// </summary>
public sealed record ListPolicyVersions2Request
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }
}
