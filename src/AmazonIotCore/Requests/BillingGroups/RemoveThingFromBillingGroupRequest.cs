using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the RemoveThingFromBillingGroup operation.
/// </summary>
public sealed record RemoveThingFromBillingGroupRequest
{
    public BillingGroupsRemoveThingFromBillingGroupRequest? Body { get; init; }
}
