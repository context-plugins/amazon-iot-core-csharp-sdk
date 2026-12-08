namespace AmazonIotCore.Requests.Policies;

/// <summary>
/// The inputs of the ListPolicyVersions operation.
/// </summary>
public sealed record ListPolicyVersionsRequest
{
    /// <summary>
    /// The policy name.
    /// </summary>
    public required string PolicyName { get; init; }
}
