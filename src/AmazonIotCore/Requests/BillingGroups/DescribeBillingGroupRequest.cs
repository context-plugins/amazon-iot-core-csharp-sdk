namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the DescribeBillingGroup operation.
/// </summary>
public sealed record DescribeBillingGroupRequest
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    public required string BillingGroupName { get; init; }
}
