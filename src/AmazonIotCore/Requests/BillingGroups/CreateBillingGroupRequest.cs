using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the CreateBillingGroup operation.
/// </summary>
public sealed record CreateBillingGroupRequest
{
    /// <summary>
    /// The name you wish to give to the billing group.
    /// </summary>
    public required string BillingGroupName { get; init; }

    public BillingGroupsRequest? Body { get; init; }
}
