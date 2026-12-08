namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the DeleteBillingGroup operation.
/// </summary>
public sealed record DeleteBillingGroupRequest
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    public required string BillingGroupName { get; init; }

    /// <summary>
    /// The expected version of the billing group. If the version of the billing group does not match the expected version specified in the request, the DeleteBillingGroup request is rejected with a VersionConflictException.
    /// </summary>
    public int? ExpectedVersion { get; init; }
}
