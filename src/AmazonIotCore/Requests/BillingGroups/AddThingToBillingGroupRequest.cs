using AmazonIotCore.Models;

namespace AmazonIotCore.Requests.BillingGroups;

/// <summary>
/// The inputs of the AddThingToBillingGroup operation.
/// </summary>
public sealed record AddThingToBillingGroupRequest
{
    public BillingGroupsAddThingToBillingGroupRequest? Body { get; init; }
}
