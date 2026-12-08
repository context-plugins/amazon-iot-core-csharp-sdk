using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the UpdateBillingGroup operation.
/// </summary>
public sealed record UpdateBillingGroupRequest
{
    /// <summary>
    /// The name of the billing group.
    /// </summary>
    public required string BillingGroupName { get; init; }

    public BillingGroupsRequestUpdateBillingGroup? Body { get; init; }
}
